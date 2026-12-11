using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;


namespace TalkifySite.Domain.ViewModels.Common;

public class GoogleReCaptchaViewModel
{
    [Required(ErrorMessage = ErrorMessages.ReCaptchaValidateError)]
    public string Captcha { get; set; }
}