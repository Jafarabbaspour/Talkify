using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Client.ContactUsInformation;
using TalkifySite.Domain.ViewModels.Common;


namespace TalkifySite.Domain.ViewModels.Client.ContactUs;

public class ClientCreateContactViewModel:GoogleReCaptchaViewModel
{
    [Display(Name = "عنوان")] 
    [MaxLength(200, ErrorMessage = ErrorMessages.MaxLengthError)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public string Subject { get; set; }
    
    [MaxLength(200, ErrorMessage = ErrorMessages.MaxLengthError)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [Display(Name = "نام و نام خانوادگی")]
    public string FullName { get; set; }

    [Display(Name = "شماره تماس")]
    [MaxLength(11, ErrorMessage = ErrorMessages.MaxLengthError)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [RegularExpression(SiteRegex.MobileRegex, ErrorMessage = ErrorMessages.NotValid)]
    public string PhoneNumber { get; set; }

    [Display(Name = "ایمیل")]
    [MaxLength(200, ErrorMessage = ErrorMessages.MaxLengthError)]
    [RegularExpression(SiteRegex.EmailRegex, ErrorMessage = ErrorMessages.NotValid)]
    public string? Email { get; set; }
    
    [Display(Name = "متن پیام")]
    [MaxLength(2000, ErrorMessage = ErrorMessages.MaxLengthError)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public string Message { get; set; }

    public ClientContactInformationViewModel? ContactInformation { get; set; }
}