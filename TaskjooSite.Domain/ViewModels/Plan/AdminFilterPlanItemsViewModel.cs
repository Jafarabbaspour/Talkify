using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.Plan;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.License;

public class AdminFilterPlanItemViewModel:BasePaging<PlanItemViewModel>
{
    [Display(Name = "مرتب سازی بر اساس"), FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
    
    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
    [Display(Name="تعداد کاربر مجاز از"), FilterInput]
    public byte? CountOfUsersFrom { get; set; }
    
    [Display(Name="تعداد کاربر مجاز تا"), FilterInput]
    public byte? CountOfUsersTo { get; set; }
    
    [Display(Name="تعداد کاربر هدیه از"), FilterInput]
    
    public byte? CountOfGiftUsersFrom { get; set; }
    
    [Display(Name="تعداد کاربر هدیه تا"), FilterInput]
    
    public byte? CountOfGiftUsersTo { get; set; }
    
    [Display(Name="قیمت از"), FilterInput]
    public int? PriceFrom { get; set; }
    
    [Display(Name="قیمت تا"), FilterInput]
    
    public int? PriceTo { get; set; }
    public int? PlanId { get; set; }
    
    [Display(Name="طول مدت پلن"), FilterInput]
    public FilterPlanLength PlanLength { get; set; }
    

}