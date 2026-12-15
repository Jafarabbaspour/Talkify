using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.License;

public class AdminFilterPlanItemViewModel:BasePaging<PlanItemViewModel>
{
    [Display(Name = "مرتب سازی بر اساس"), FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
    
    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
    [Display(Name="تعداد کاربر مجاز از"), FilterInput]
    public int? CountOfUsersFrom { get; set; }
    
    [Display(Name="تعداد کاربر مجاز تا"), FilterInput]
    public int? CountOfUsersTo { get; set; }
    
    [Display(Name="تعداد کاربر هدیه از"), FilterInput]
    
    public byte? CountOfGiftUsersFrom { get; set; }
    
    [Display(Name="تعداد کاربر هدیه تا"), FilterInput]
    
    public byte? CountOfGiftUsersTo { get; set; }
    
    [Display(Name="قیمت از"), FilterInput]
    public long? PriceFrom { get; set; }
    
    [Display(Name="قیمت تا"), FilterInput]
    
    public long? PriceTo { get; set; }
    public int? PlanId { get; set; }

    // set by the server (discount modal), never read from the request
    public List<int>? PlanIds { get; set; }
    
    [Display(Name="طول مدت پلن"), FilterInput]
    public FilterPlanLength PlanLength { get; set; }
    

}