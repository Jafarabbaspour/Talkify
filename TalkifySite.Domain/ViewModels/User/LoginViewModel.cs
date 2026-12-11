using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Client.User;

public class LoginViewModel
{
    [Display(Name = "شماره همراه")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [RegularExpression(@"^[0۰٠][9۹٩][0-9۰-۹٠-٩]{9}$", ErrorMessage = ErrorMessages.NotValid)]
    public string PhoneNumber { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }

    public bool UsePassword { get; set; }

    [Display(Name = "رمز عبور")]
    [DataType(DataType.Password)]
    [MaxLength(500, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? Password { get; set; }
}
