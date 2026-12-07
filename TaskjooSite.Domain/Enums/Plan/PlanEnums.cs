using System.ComponentModel.DataAnnotations;

namespace TaskjooSite.Domain.Enums.Plan;

public enum PlanType
{
    [Display(Name = "تجاری")] Commercial,
    [Display(Name = "شخصی")] Personal,
    [Display(Name = "سازمانی")] Organization,
}

public enum PricingType
{
    [Display(Name = "پولی")] Paid,
    [Display(Name = "رایگان")] Free
}
public enum PlanLength
{
    [Display(Name = "یک ماهه")] OneMonth,
    [Display(Name = "سه ماهه")] ThreeMonth,
    [Display(Name = "شش ماهه")] SixMonth,
    [Display(Name = "یک ساله")] OneYear,
    [Display(Name = "نامحدود")] NoLimited
}
public enum FilterPlanLength
{
    [Display(Name = "همه")] All,
    [Display(Name = "یک ماهه")] OneMonth,
    [Display(Name = "سه ماهه")] ThreeMonth,
    [Display(Name = "شش ماهه")] SixMonth,
    [Display(Name = "یک ساله")] OneYear,
    [Display(Name = "نامحدود")] NoLimited
    
}
