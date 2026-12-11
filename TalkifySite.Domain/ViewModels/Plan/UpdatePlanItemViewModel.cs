using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Enums.Plan;

namespace TalkifySite.Domain.ViewModels.License;

public class UpdatePlanItemViewModel
{
    public int Id { get; set; }
    
    [Display(Name="تعداد کاربر مجاز"), FilterInput]
    public int CountOfUsers { get; set; }
    
    [Display(Name="تعداد کاربر هدیه"), FilterInput]
    public byte CountOfGiftUsers { get; set; }
    
    [Display(Name="قیمت از"), FilterInput]
    public int? PriceFrom { get; set; }
    
    [Display(Name="قیمت تا"), FilterInput]
    public int? PriceTo { get; set; }
    
    [Display(Name="میزان حجم اختصاص یافته"), FilterInput]
    public string AllocatedSpace { get; set; }
    
    [Display(Name="فضای ضبط (مگابایت)")]
    public int StorageMb { get; set; }

    [Display(Name="حداکثر مدت جلسه (دقیقه، ۰ = نامحدود)")]
    public int MaxMeetingMinutes { get; set; }

    [Display(Name="عنوان آیتم"), FilterInput]
    public int PlanId { get; set; }
    
    [Display(Name="قیمت (تومان)")]
    public int Price { get; set; }
    
    [Display(Name="توضیحات اضافی")]
    public string? AdditionalInfo { get; set; }
    
    [Display(Name="طول مدت پلن")]
    public PlanLength PlanLength { get; set; }
}