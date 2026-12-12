using System.Security.Cryptography;
using System.Text;
using TalkifySite.Application.Cache;
using TalkifySite.Application.DTOs.Captcha;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.Models.Captcha;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Captcha;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace TalkifySite.Application.Services.Implementations;

public class CaptchaService(
    ICaptchaRepository captchaRepository,
    ICaptchaSettingRepository captchaSettingRepository,
    HttpClient httpClient,
    IMemoryCacheService memoryCacheService,
    ILogger<CaptchaService> logger) : ICaptchaService
{
    private const decimal MinimumRecaptchaV3Score = 0.5m;
    private static readonly TimeSpan ChallengeExpiration = TimeSpan.FromMinutes(5);

    // reading and removing a challenge must be one step, or parallel posts could reuse one answer
    private static readonly SemaphoreSlim ChallengeLock = new(1, 1);

    #region Site

    public async Task<ClientCaptchaViewModel?> GetCaptchaBySectionAsync(CaptchaSection section)
    {
        var current = await GetSectionCaptchaAsync(section);

        if (current.Type == CaptchaType.None)
            return null;

        var model = new ClientCaptchaViewModel
        {
            CaptchaSection = section,
            CaptchaType = current.Type,
            SiteKey = current.SiteKey
        };

        if (current.Type is CaptchaType.ImageCaptcha or CaptchaType.MathCaptcha)
            await AddChallengeAsync(model);

        return model;
    }

    public async Task<Result> VerifyAsync(CaptchaSection section, IFormCollection form)
    {
        var current = await GetSectionCaptchaAsync(section);

        var passed = current.Type switch
        {
            CaptchaType.None => true,
            CaptchaType.ImageCaptcha or CaptchaType.MathCaptcha =>
                await VerifyChallengeAsync(section, current.Type, form["CaptchaChallengeId"], form["CaptchaToken"]),
            CaptchaType.GoogleRecaptchaV2 =>
                await VerifyGoogleAsync(form["g-recaptcha-response"], current.SecretKey) is { Success: true },
            CaptchaType.GoogleRecaptchaV3 =>
                await VerifyGoogleAsync(form["CaptchaToken"], current.SecretKey) is { Success: true } v3 &&
                v3.Score >= MinimumRecaptchaV3Score &&
                v3.Action == section.ToString(),
            CaptchaType.ARCaptcha => await VerifyArCaptchaAsync(form["arcaptcha-token"], current),
            _ => false
        };

        return passed ? Result.Success() : Result.Failure(ErrorMessages.ReCaptchaValidateError);
    }

    #endregion

    #region Admin

    public async Task<List<AdminSideCaptchaViewModel>> GetAllCaptchaAsync() =>
        (await captchaRepository.GetAllAsync())
        .OrderBy(s => s.Id)
        .Select(s => new AdminSideCaptchaViewModel
        {
            Id = s.Id,
            Title = s.Title,
            CaptchaType = s.CaptchaType,
            IsActive = s.IsActive,
            HasKeys = HasKeys(s)
        })
        .ToList();

    public async Task<Result<AdminSideUpdateCaptchaViewModel>> FillModelForEditAsync(short id)
    {
        var captcha = id < 1 ? null : await captchaRepository.GetByIdAsync(id);

        if (captcha is null)
            return Result.Failure<AdminSideUpdateCaptchaViewModel>(ErrorMessages.NotFoundError);

        return new AdminSideUpdateCaptchaViewModel
        {
            Id = captcha.Id,
            Title = captcha.Title,
            CaptchaType = captcha.CaptchaType,
            SiteKey = captcha.SiteKey,
            SecretKey = captcha.SecretKey,
            IsActive = captcha.IsActive
        };
    }

    public async Task<Result> UpdateCaptchaAsync(AdminSideUpdateCaptchaViewModel model)
    {
        var captcha = model.Id < 1 ? null : await captchaRepository.GetByIdAsync(model.Id);

        if (captcha is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        captcha.Title = model.Title.Trim();
        captcha.SiteKey = model.SiteKey?.Trim() ?? string.Empty;
        captcha.SecretKey = model.SecretKey?.Trim() ?? string.Empty;
        captcha.IsActive = model.IsActive;

        if (captcha.IsActive && !HasKeys(captcha))
            return Result.Failure(ErrorMessages.CaptchaKeysRequiredError);

        if (!captcha.IsActive &&
            await captchaSettingRepository.AnyAsync(s => s.CaptchaType == captcha.CaptchaType))
            return Result.Failure(ErrorMessages.CaptchaInUseError);

        captchaRepository.Update(captcha);
        await captchaRepository.SaveChangesAsync();
        await ClearSectionCacheAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<AdminSideUpdateCaptchaSettingViewModel> FillSettingsForEditAsync()
    {
        var settings = await captchaSettingRepository.GetAllAsync();

        return new AdminSideUpdateCaptchaSettingViewModel
        {
            CaptchaSettings = Enum.GetValues<CaptchaSection>()
                .Select(section => new AdminSideCaptchaSettingViewModel
                {
                    CaptchaSection = section,
                    CaptchaType = settings.FirstOrDefault(s => s.CaptchaSection == section)?.CaptchaType
                                  ?? CaptchaType.MathCaptcha
                })
                .ToList(),
            AvailableTypes = await GetAvailableTypesAsync()
        };
    }

    public async Task<Result> UpdateCaptchaSettingsAsync(AdminSideUpdateCaptchaSettingViewModel model)
    {
        var requested = model.CaptchaSettings;

        if (requested.Count == 0 ||
            requested.Any(s => !Enum.IsDefined(s.CaptchaSection)) ||
            requested.DistinctBy(s => s.CaptchaSection).Count() != requested.Count)
            return Result.Failure(ErrorMessages.BadRequestError);

        var available = await GetAvailableTypesAsync();

        if (requested.Any(s => !available.Contains(s.CaptchaType)))
            return Result.Failure(ErrorMessages.CaptchaKeysRequiredError);

        foreach (var item in requested)
        {
            var setting = await captchaSettingRepository.FirstOrDefaultAsync(
                s => s.CaptchaSection == item.CaptchaSection);

            if (setting is null)
            {
                await captchaSettingRepository.InsertAsync(new CaptchaSetting
                {
                    CaptchaSection = item.CaptchaSection, CaptchaType = item.CaptchaType
                });
            }
            else
            {
                setting.CaptchaType = item.CaptchaType;
                captchaSettingRepository.Update(setting);
            }
        }

        await captchaSettingRepository.SaveChangesAsync();
        await ClearSectionCacheAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    #endregion

    #region Section setting

    /// <summary>Server side only: it carries the secret key.</summary>
    public class SectionCaptcha
    {
        public CaptchaType Type { get; set; }
        public string? SiteKey { get; set; }
        public string? SecretKey { get; set; }
    }

    private Task<SectionCaptcha> GetSectionCaptchaAsync(CaptchaSection section) =>
        memoryCacheService.GetOrCreateAsync(CacheKey.Format(CacheKeys.CaptchaSection, section), async () =>
        {
            var setting = await captchaSettingRepository.FirstOrDefaultAsync(s => s.CaptchaSection == section);
            var type = setting?.CaptchaType ?? CaptchaType.MathCaptcha;

            if (!NeedsKeys(type))
                return new SectionCaptcha { Type = type };

            var captcha = await captchaRepository.FirstOrDefaultAsync(s => s.CaptchaType == type && s.IsActive);

            if (captcha is not null && HasKeys(captcha))
                return new SectionCaptcha { Type = type, SiteKey = captcha.SiteKey, SecretKey = captcha.SecretKey };

            // the admin pages do not allow this; if the data says so anyway, stay protected without locking people out
            logger.LogError("Captcha {Type} of section {Section} has no active keys; math captcha is used", type,
                section);

            return new SectionCaptcha { Type = CaptchaType.MathCaptcha };
        });

    private Task ClearSectionCacheAsync() => memoryCacheService.RemoveByPrefixAsync(CacheKeys.CaptchaSectionPrefix);

    private async Task<List<CaptchaType>> GetAvailableTypesAsync()
    {
        var ready = (await captchaRepository.GetAllAsync())
            .Where(s => s.IsActive && HasKeys(s))
            .Select(s => s.CaptchaType)
            .ToHashSet();

        return Enum.GetValues<CaptchaType>().Where(type => !NeedsKeys(type) || ready.Contains(type)).ToList();
    }

    private static bool NeedsKeys(CaptchaType type) =>
        type is CaptchaType.GoogleRecaptchaV2 or CaptchaType.GoogleRecaptchaV3 or CaptchaType.ARCaptcha;

    private static bool HasKeys(Captcha captcha) =>
        !string.IsNullOrWhiteSpace(captcha.SiteKey) && !string.IsNullOrWhiteSpace(captcha.SecretKey);

    #endregion

    #region Providers

    private Task<GoogleCaptchaVerificationResponseDto?> VerifyGoogleAsync(string? token, string? secret) =>
        string.IsNullOrWhiteSpace(token)
            ? Task.FromResult<GoogleCaptchaVerificationResponseDto?>(null)
            // posted in the body: the secret key must not end up in an address
            : SendAsync<GoogleCaptchaVerificationResponseDto>(ApiUrls.GoogleRecaptcha,
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["secret"] = secret!,
                    ["response"] = token
                }));

    private async Task<bool> VerifyArCaptchaAsync(string? token, SectionCaptcha current)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        var body = JsonConvert.SerializeObject(new ArCaptchaVerificationRequestDto
        {
            ChallengeId = token, SiteKey = current.SiteKey!, SecretKey = current.SecretKey!
        });

        var response = await SendAsync<ArCaptchaVerificationResponseDto>(ApiUrls.ArCaptchaVerificationUrl,
            new StringContent(body, Encoding.UTF8, "application/json"));

        return response is { Success: true };
    }

    private async Task<T?> SendAsync<T>(string url, HttpContent content) where T : class
    {
        try
        {
            using var response = await httpClient.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
                return JsonConvert.DeserializeObject<T>(await response.Content.ReadAsStringAsync());

            logger.LogError("Captcha provider answered {StatusCode}", (int)response.StatusCode);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogError(exception, "Captcha provider could not be reached or sent an unreadable answer");
        }

        return null;
    }

    #endregion

    #region Self-hosted captcha (Image / Math)

    private async Task AddChallengeAsync(ClientCaptchaViewModel model)
    {
        var challengeId = Guid.NewGuid().ToString("N");
        string answer;

        if (model.CaptchaType == CaptchaType.MathCaptcha)
        {
            var (question, result) = GenerateMathChallenge();
            model.CaptchaQuestion = question;
            answer = result.ToString();
        }
        else
        {
            answer = GenerateImageCaptchaText();
            model.CaptchaImageDataUrl = "data:image/svg+xml;base64," +
                                        Convert.ToBase64String(Encoding.UTF8.GetBytes(GenerateCaptchaSvg(answer)));
        }

        model.CaptchaChallengeId = challengeId;

        // the form and type are part of the stored value, so an answer only works where it was asked
        var stored = ChallengeValue(model.CaptchaSection, model.CaptchaType, answer);

        await memoryCacheService.SetAsync(CacheKey.Format(CacheKeys.CaptchaChallengeAnswer, challengeId),
            () => Task.FromResult(stored), ChallengeExpiration);
    }

    private async Task<bool> VerifyChallengeAsync(CaptchaSection section, CaptchaType type, string? challengeId,
        string? userAnswer)
    {
        if (string.IsNullOrWhiteSpace(challengeId) || string.IsNullOrWhiteSpace(userAnswer))
            return false;

        var key = CacheKey.Format(CacheKeys.CaptchaChallengeAnswer, challengeId);
        string? expected;

        await ChallengeLock.WaitAsync();
        try
        {
            // one try per challenge; an unknown id gives null
            expected = await memoryCacheService.GetOrCreateAsync(key, () => Task.FromResult(string.Empty),
                TimeSpan.FromSeconds(1));
            await memoryCacheService.RemoveAsync(key);
        }
        finally
        {
            ChallengeLock.Release();
        }

        // Persian and Arabic keyboard digits
        var given = ChallengeValue(section, type, userAnswer.Trim().ConvertToEnglishNumber());

        return string.Equals(expected, given, StringComparison.OrdinalIgnoreCase);
    }

    private static string ChallengeValue(CaptchaSection section, CaptchaType type, string answer) =>
        $"{section}|{type}|{answer}";

    private static (string Question, int Answer) GenerateMathChallenge()
    {
        var first = RandomNumberGenerator.GetInt32(1, 20);
        var second = RandomNumberGenerator.GetInt32(1, 10);

        if (RandomNumberGenerator.GetInt32(2) == 0 || first < second)
            return ($"{first} + {second} = ?", first + second);

        return ($"{first} - {second} = ?", first - second);
    }

    private static string GenerateImageCaptchaText(int length = 5)
    {
        const string chars = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
        return RandomNumberGenerator.GetString(chars, length);
    }

    // shortcut: the letters are SVG text, so a bot written for this site can read them; draw real pixels if that happens
    private static string GenerateCaptchaSvg(string text)
    {
        var random = Random.Shared;
        const int width = 160;
        const int height = 56;

        var svg = new StringBuilder();
        svg.Append($"<svg xmlns='http://www.w3.org/2000/svg' width='{width}' height='{height}' viewBox='0 0 {width} {height}'>");
        svg.Append("<rect width='100%' height='100%' fill='#eef1f6'/>");

        for (var i = 0; i < 5; i++)
            svg.Append($"<line x1='{random.Next(width)}' y1='{random.Next(height)}' x2='{random.Next(width)}' y2='{random.Next(height)}' stroke='#{random.Next(0x9aa4b2, 0xc4ccd8):x6}' stroke-width='1'/>");

        var spacing = width / (text.Length + 1);
        for (var i = 0; i < text.Length; i++)
        {
            var x = spacing * (i + 1);
            var y = height / 2 + random.Next(2, 14);
            var rotate = random.Next(-25, 25);
            svg.Append($"<text x='{x}' y='{y}' font-size='26' font-family='Tahoma,Arial,sans-serif' font-weight='700' fill='#{random.Next(0x2b3648, 0x51607a):x6}' text-anchor='middle' transform='rotate({rotate} {x} {y})'>{text[i]}</text>");
        }

        for (var i = 0; i < 25; i++)
            svg.Append($"<circle cx='{random.Next(width)}' cy='{random.Next(height)}' r='1' fill='#{random.Next(0xb0b8c4, 0xd6dce4):x6}'/>");

        svg.Append("</svg>");
        return svg.ToString();
    }

    #endregion
}
