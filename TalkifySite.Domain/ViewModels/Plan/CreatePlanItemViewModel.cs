using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Enums.Plan;

namespace TalkifySite.Domain.ViewModels.License;

public class CreatePlanItemViewModel
{
    
    [Display(Name="تعداد کاربر مجاز")]
    public int CountOfUsers { get; set; }
    
    [Display(Name="تعداد کاربر هدیه")]
    public byte CountOfGiftUsers { get; set; }
    
    [Display(Name="میزان حجم اختصاص یافته")]
    public string? AllocatedSpace { get; set; }
    
    [Display(Name="فضای ضبط (مگابایت)")]
    public int StorageMb { get; set; }

    [Display(Name="حداکثر مدت جلسه (دقیقه، ۰ = نامحدود)")]
    public int MaxMeetingMinutes { get; set; }

    [Display(Name="تعداد تصویر همزمان (۰ = نامحدود)"), Range(0, 1000)]
    public int MaxCameras { get; set; }

    [Display(Name="عنوان آیتم")]
    public int PlanId { get; set; }
    
    [Display(Name="قیمت (تومان)")]
    public long Price { get; set; }
    
    [Display(Name="توضیحات اضافی")]
    public string? AdditionalInfo { get; set; }
    
    [Display(Name="طول مدت پلن")]
    public PlanLength PlanLength { get; set; }
    
}