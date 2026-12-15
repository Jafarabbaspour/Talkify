using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.SettingMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Setting;
using TalkifySite.Domain.ViewModels.Setting;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.SiteSetting;

namespace TalkifySite.Application.Services.Implementations;

public class SettingService(ISettingRepository settingRepository, ITaxInfoRepository taxInfoRepository) : ISettingService
{
    private SiteInfo? _site;

    public async Task<SiteInfo> GetSiteAsync()
    {
        if (_site is not null) return _site;

        // every page asks for this: only these columns, never the signature image
        var setting = (await settingRepository.GetAllAsync(
            x => new { x.SiteName, x.Favicon, x.IsUserChatEnabled, x.Privacy }, x => x.Id == 1)).FirstOrDefault();
        // "Default" and default-*.* are the seed placeholders
        return _site = new SiteInfo(
            string.IsNullOrWhiteSpace(setting?.SiteName) || setting.SiteName == "Default" ? "تاکیفای" : setting.SiteName,
            setting?.Favicon?.EndsWith(".ico", StringComparison.OrdinalIgnoreCase) == true ? setting.Favicon : null,
            setting?.IsUserChatEnabled ?? true,
            string.IsNullOrWhiteSpace(setting?.Privacy) ? null : setting.Privacy);
    }

    public async Task<InvoiceSeller> GetSellerAsync()
    {
        var info = await taxInfoRepository.FirstOrDefaultAsync(x => !x.IsDeleted);
        var name = string.IsNullOrWhiteSpace(info?.Name) ? (await GetSiteAsync()).Name : info.Name;
        return new InvoiceSeller(name, info?.Phone, info is null ? new TaxDetailsViewModel() : DetailsOf(info), info?.Signature);
    }

    public async Task<AdminTaxInfoViewModel> GetTaxInfoAsync()
    {
        var info = await taxInfoRepository.FirstOrDefaultAsync(x => !x.IsDeleted) ?? new TaxInfo();
        return new AdminTaxInfoViewModel
        {
            Name = info.Name, Phone = info.Phone,
            NationalId = info.NationalId,
            EconomicCode = info.EconomicCode,
            RegistrationNumber = info.RegistrationNumber,
            Address = info.Address,
            PostalCode = info.PostalCode,
            TaxNumber = info.TaxNumber,
            SignaturePreview = info.Signature is null ? null : "data:image/png;base64," + Convert.ToBase64String(info.Signature)
        };
    }

    public async Task<Result> UpdateTaxInfoAsync(AdminTaxInfoViewModel model)
    {
        var info = await taxInfoRepository.FirstOrDefaultAsync(x => !x.IsDeleted);
        if (info is null) await taxInfoRepository.InsertAsync(info = new TaxInfo());

        if (model.SignatureFile is { } signature)
        {
            const string invalid = "امضا باید تصویر PNG با حجم حداکثر ۵۰۰ کیلوبایت باشد.";
            if (signature.Length > 500 * 1024 || !Path.GetExtension(signature.FileName).Equals(".png", StringComparison.OrdinalIgnoreCase) || !signature.IsImage())
                return Result.Failure(invalid);
            using var bytes = new MemoryStream();
            await signature.CopyToAsync(bytes);
            // the invoice is drawn with it: a renamed file of another kind would break every official invoice
            if (!bytes.ToArray().AsSpan().StartsWith(new byte[] { 0x89, (byte)'P', (byte)'N', (byte)'G' })) return Result.Failure(invalid);
            info.Signature = bytes.ToArray();
        }

        info.Name = model.Name?.Trim();
        info.Phone = model.Phone?.Trim().ToEnglishNumbers();
        info.NationalId = model.NationalId?.Trim().ToEnglishNumbers();
        info.EconomicCode = model.EconomicCode?.Trim().ToEnglishNumbers();
        info.RegistrationNumber = model.RegistrationNumber?.Trim().ToEnglishNumbers();
        info.Address = model.Address?.Trim().ToEnglishNumbers();
        info.PostalCode = model.PostalCode?.Trim().ToEnglishNumbers();
        info.TaxNumber = model.TaxNumber?.Trim().ToEnglishNumbers();

        await taxInfoRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    private static TaxDetailsViewModel DetailsOf(TaxInfo info) => new()
    {
        NationalId = info.NationalId, EconomicCode = info.EconomicCode, RegistrationNumber = info.RegistrationNumber, Address = info.Address, PostalCode = info.PostalCode, TaxNumber = info.TaxNumber
    };

    #region FillModelForUpdateASync

    public async Task<Result<AdminSiteSettingUpdateViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<AdminSiteSettingUpdateViewModel>(ErrorMessages.BadRequestError);

        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<AdminSiteSettingUpdateViewModel>(ErrorMessages.NullValue);

        return siteSetting.MapAdminSettingUpdateViewModel();
    }

    #endregion

    #region UpdateAsync

    public async Task<Result> UpdateAsync(AdminSiteSettingUpdateViewModel model)
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure(ErrorMessages.NullValue);

        if (model.LogoFile is not null)
        {
            if (!model.LogoFile.IsImage())
                return Result.Failure(ErrorMessages.FileFormatError);
            var imagName = await model.LogoFile.AddImageToServer(FilePaths.SiteSettings, checkImageFormat: false,
                deleteFileName: siteSetting.Logo);
            model.LogoName = imagName.Value;
        }

        if (model.FooterLogoFile is not null)
        {
            if (!model.FooterLogoFile.IsImage())
                return Result.Failure(ErrorMessages.FileFormatError);
            var imagName = await model.FooterLogoFile.AddImageToServer(FilePaths.SiteSettings, checkImageFormat: false,
                deleteFileName: siteSetting.FooterLogo);
            model.FooterLogoName = imagName.Value;
        }

        if (model.FaviconFile is not null)
        {
            if (!model.FaviconFile.IsIcon())
                return Result.Failure(ErrorMessages.FileFormatError);
            var favIconName =
                await model.FaviconFile.AddIconToServer(FilePaths.SiteSettings, deleteFileName: siteSetting.Favicon);
            model.FaviconName = favIconName.Value;
        }

        if (model.MainPageImageFile is not null)
        {
            if (!model.MainPageImageFile.IsImage())
                return Result.Failure(ErrorMessages.FileFormatError);
            var jonListImageName = await model.MainPageImageFile.AddImageToServer(FilePaths.SiteSettings,
                checkImageFormat: false, deleteFileName: siteSetting.MainPageImage);
            model.MainPageImageName = jonListImageName.Value;
        }

        siteSetting.MapAdminSetting(model);

        settingRepository.Update(siteSetting);
        await settingRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    #endregion

    #region SiteLogo

    public async Task<Result<string>> SiteLogoAsync()
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<string>(ErrorMessages.NullValue);

        return siteSetting.Logo;
    }

    public async Task<Result<string>> SiteFavIconAsync()
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<string>(ErrorMessages.NullValue);

        return siteSetting.Favicon;
    }

    public async Task<Result<FooterSiteSettingUpdateViewModel>> GetFooterItems()
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<FooterSiteSettingUpdateViewModel>(ErrorMessages.NullValue);

        return siteSetting.MapFooterSetting();
    }

    public async Task<Result<string>> GetRules()
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<string>(ErrorMessages.NullValue);

        return siteSetting.Rules;
    }

    #endregion
}