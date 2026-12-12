using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Captcha;

public class AdminSideCaptchaViewModel
{
    public short Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public CaptchaType CaptchaType { get; set; }

    public bool IsActive { get; set; }

    public bool HasKeys { get; set; }
}

public class AdminSideUpdateCaptchaViewModel
{
    public short Id { get; set; }

    [Display(Name = "عنوان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(300, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "کلید سایت (Site Key)")]
    [MaxLength(500, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? SiteKey { get; set; }

    [Display(Name = "کلید مخفی (Secret Key)")]
    [MaxLength(500, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? SecretKey { get; set; }

    [Display(Name = "نوع")]
    public CaptchaType CaptchaType { get; set; }

    [Display(Name = "فعال")]
    public bool IsActive { get; set; }
}

public class AdminSideCaptchaSettingViewModel
{
    public CaptchaSection CaptchaSection { get; set; }

    public CaptchaType CaptchaType { get; set; }
}

public class AdminSideUpdateCaptchaSettingViewModel
{
    public List<AdminSideCaptchaSettingViewModel> CaptchaSettings { get; set; } = [];

    /// <summary>The types that can be chosen: keyed providers only appear once their keys are set and active.</summary>
    public List<CaptchaType> AvailableTypes { get; set; } = [];
}
