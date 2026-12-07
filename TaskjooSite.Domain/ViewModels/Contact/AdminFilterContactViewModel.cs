using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.ContactUs;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Admin.ContactUs;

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