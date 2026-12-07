using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Shared;

namespace TaskjooSite.Domain.ViewModels.Admin.ContactUsInformation;

public class AdminUpdateContactUsInformationViewModel
{
    public int Id { get; set; }

    [Display(Name = "بازه زمانی پشتیبانی")]
    public string TimeToContact { get; set; }
    
    [MaxLength(150, ErrorMessage = ErrorMessages.MaxLengthError)]
    [Display(Name = "ایمیل")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [RegularExpression(SiteRegex.EmailRegex, ErrorMessage = ErrorMessages.NotValid)]
    public string Email { get; set; }

    [MaxLength(150, ErrorMessage = ErrorMessages.MaxLengthError)]
    [Display(Name = "تلفن")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public string PhoneNumber { get; set; }

    [MaxLength(500, ErrorMessage = ErrorMessages.MaxLengthError)]
    [Display(Name = "آدرس")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public string Address { get; set; }

    
}