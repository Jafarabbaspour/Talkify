using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Plan;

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
    [Display(Name = "نامحدود")] NoLimited,
    [Display(Name = "یک روزه")] OneDay
}

/// <summary>Which price card a plan is. Webinar plans are one-time passes that sit beside the subscription.</summary>
public enum PlanProduct
{
    [Display(Name = "عمومی")] General,
    [Display(Name = "کلاس")] Class,
    [Display(Name = "جلسه")] Meeting,
    [Display(Name = "وبینار")] Webinar
}

public enum FilterPlanLength
{
    [Display(Name = "همه")] All,
    [Display(Name = "یک ماهه")] OneMonth,
    [Display(Name = "سه ماهه")] ThreeMonth,
    [Display(Name = "شش ماهه")] SixMonth,
    [Display(Name = "یک ساله")] OneYear,
    [Display(Name = "نامحدود")] NoLimited,
    [Display(Name = "یک روزه")] OneDay
}
