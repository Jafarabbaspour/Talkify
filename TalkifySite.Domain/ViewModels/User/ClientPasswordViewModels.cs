using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Client.User;

/// <summary>What the password page needs to know: only whether a password exists, never the hash.</summary>
public class ClientPasswordPageViewModel
{
    public bool HasPassword { get; set; }
    public string Mobile { get; set; }
    public ClientChangeCurrentPasswordViewModel Change { get; set; } = new();
    public ClientSetPasswordWithCodeViewModel Set { get; set; } = new();
}

/// <summary>Change a password the user knows. Not sanitized: that would alter characters such as &lt; or &amp;.</summary>
[IgnoreSanitize]
public class ClientChangeCurrentPasswordViewModel
{
    [Display(Name = "رمز فعلی")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(128, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string CurrentPassword { get; set; }

    [Display(Name = "رمز تازه")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MinLength(8, ErrorMessage = ErrorMessages.MinLengthError)]
    [MaxLength(128, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string NewPassword { get; set; }

    [Display(Name = "تکرار رمز تازه")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [Compare(nameof(NewPassword), ErrorMessage = ErrorMessages.PasswordCompareError)]
    [MaxLength(128, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string ConfirmNewPassword { get; set; }
}

/// <summary>Set a password with a code sent by SMS: for accounts that have none, or that forgot it.</summary>
[IgnoreSanitize]
public class ClientSetPasswordWithCodeViewModel
{
    [Display(Name = "کد تأیید")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(6, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Code { get; set; }

    [Display(Name = "رمز تازه")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MinLength(8, ErrorMessage = ErrorMessages.MinLengthError)]
    [MaxLength(128, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string NewPassword { get; set; }

    [Display(Name = "تکرار رمز تازه")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [Compare(nameof(NewPassword), ErrorMessage = ErrorMessages.PasswordCompareError)]
    [MaxLength(128, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string ConfirmNewPassword { get; set; }
}
