using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Shared;


namespace TaskjooSite.Domain.ViewModels.Common;

public class GoogleReCaptchaViewModel
{
    [Required(ErrorMessage = ErrorMessages.ReCaptchaValidateError)]
    public string Captcha { get; set; }
}