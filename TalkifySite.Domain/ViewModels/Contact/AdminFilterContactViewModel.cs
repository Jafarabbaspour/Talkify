using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.ContactUs;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Admin.ContactUs;

public class AdminFilterContactViewModel:BasePaging<AdminContactViewModel>
{
    [FilterInput]
    [Display(Name = "عنوان")]
    public string? Title { get; set; }
    [Display(Name = "ایمیل")]

    [FilterInput]
    public string Email { get; set; }
    [Display(Name = "وضعیت حذف ")]
        
    [FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    [Display(Name = "مرتب سازی بر اساس")]

    [FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
    [Display(Name = "وضعیت")]
    [FilterInput]
    public ContactUsStatus ContactUsStatus { get; set; }
    
}