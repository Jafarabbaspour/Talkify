using TalkifySite.Domain.Enums.Captcha;

namespace TalkifySite.Domain.ViewModels.Captcha;

/// <summary>What the page needs to show a captcha. It must never carry the secret key.</summary>
public class ClientCaptchaViewModel
{
    public CaptchaSection CaptchaSection { get; set; }

    public CaptchaType CaptchaType { get; set; }

    public string? SiteKey { get; set; }

    /// <summary>Image and math captcha: which stored answer this challenge belongs to.</summary>
    public string? CaptchaChallengeId { get; set; }

    public string? CaptchaQuestion { get; set; }

    public string? CaptchaImageDataUrl { get; set; }
}
