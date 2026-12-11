using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Client.User;

public class OtpCodeViewModel
{
    [Display(Name = "کد تایید")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [RegularExpression(@"^[0-9۰-۹٠-٩]{6}$", ErrorMessage = ErrorMessages.NotValid)]
    public string Code { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
