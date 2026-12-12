using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Captcha;

/// <summary>Which captcha one form uses.</summary>
public class CaptchaSetting : BaseEntity<short>
{
    #region Properties

    public CaptchaType CaptchaType { get; set; }

    public CaptchaSection CaptchaSection { get; set; }

    #endregion
}
