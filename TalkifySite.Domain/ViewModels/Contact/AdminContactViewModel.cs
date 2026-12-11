using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Admin.ContactUs;

public class AdminContactViewModel
{
    public int Id { get; set; }
    [Display(Name = "عنوان")]
    public string Subject { get; set; }
    
    [Display(Name = "نام و نام خانوادگی")]
    public string FullName { get; set; }
    
    [Display(Name = "شماره تماس")]
    [RegularExpression(SiteRegex.MobileRegex, ErrorMessage = ErrorMessages.NotValid)]
    public string PhoneNumber { get; set; }
    
    [Display(Name = "ایمیل")]
    [RegularExpression(SiteRegex.EmailRegex, ErrorMessage = ErrorMessages.NotValid)]
    public string Email { get; set; }

    
    public string Answer { get; set; }

    public DateTime CreateDate { get; set; }

    public bool IsDeleted { get; set; }

    
}