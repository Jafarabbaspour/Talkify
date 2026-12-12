using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Captcha;

/// <summary>Keys of a captcha provider. Only the Google and ArCaptcha types need a row.</summary>
public class Captcha : BaseEntity<short>
{
    #region Properties

    public string Title { get; set; } = string.Empty;

    public string SiteKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public CaptchaType CaptchaType { get; set; }

    public bool IsActive { get; set; }

    #endregion
}
