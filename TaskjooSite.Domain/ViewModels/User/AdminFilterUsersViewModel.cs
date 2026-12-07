using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.User;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Admin.User;

public class AdminFilterUsersViewModel : BasePaging<AdminUserViewModel>
{
    [Display(Name="نام")]
    [FilterInput]
    public string? FirstName { get; set; }  
    
    [Display(Name="نام خانوادگی")]
    [FilterInput]
    public string? LastName { get; set; }
    
    [Display(Name="شماره همراه")]
    [FilterInput]
    public string? Mobile { get; set; }

    [Display(Name = "وضعیت حساب کاربری")]
    [FilterInput]
    public UserActiveStatus UserActiveStatus { get; set; }

    [Display(Name = "مرتب سازی بر اساس")]
    [FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
    
    [Display(Name = "وضعیت حذف")]
    [FilterInput]
    public DeleteStatus DeleteStatus { get; set; }  
}