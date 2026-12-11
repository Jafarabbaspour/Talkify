using System.ComponentModel.DataAnnotations;
using GemShell.Domain.Enums.SmsProvider;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.SmsProvider;

public class AdminSideUpdateSmsProviderViewModel
{
    public byte Id { get; set; }

    [Display(Name = "عنوان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(150, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }

    [Display(Name = "نوع سرویس")]
    public string? SmsProviderType { get; set; }

    [Display(Name = "کلید API")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(450, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string ApiKey { get; set; }

    /// <summary>Only for showing the right fields; the stored type never changes.</summary>
    public SmsProviderType Type { get; set; }

    [Display(Name = "نام کاربری")]
    [MaxLength(100, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? UserName { get; set; }

    [Display(Name = "شماره خط ارسال")]
    [MaxLength(20, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? SenderNumber { get; set; }

    [Display(Name = "الگوی کد تأیید")]
    [MaxLength(100, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? OtpTemplate { get; set; }

    [Display(Name = "پنل فعال")]
    public bool IsDefault { get; set; }
}