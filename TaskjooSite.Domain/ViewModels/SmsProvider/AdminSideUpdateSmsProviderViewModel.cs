using System.ComponentModel.DataAnnotations;
using GemShell.Domain.Enums.SmsProvider;
using TaskjooSite.Domain.Shared;

namespace TaskjooSite.Domain.ViewModels.SmsProvider;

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
}