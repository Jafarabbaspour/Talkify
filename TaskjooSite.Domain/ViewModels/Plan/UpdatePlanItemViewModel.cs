using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TaskjooSite.Domain.Enums.Plan;

namespace TaskjooSite.Domain.ViewModels.License;

public class UpdatePlanItemViewModel
{
    public int Id { get; set; }
    
    [Display(Name="تعداد کاربر مجاز"), FilterInput]
    public byte CountOfUsers { get; set; }
    
    [Display(Name="تعداد کاربر هدیه"), FilterInput]
    public byte CountOfGiftUsers { get; set; }
    
    [Display(Name="قیمت از"), FilterInput]
    public int? PriceFrom { get; set; }
    
    [Display(Name="قیمت تا"), FilterInput]
    public int? PriceTo { get; set; }
    
    [Display(Name="میزان حجم اختصاص یافته"), FilterInput]
    public string AllocatedSpace { get; set; }
    
    [Display(Name="عنوان آیتم"), FilterInput]
    public int PlanId { get; set; }
    
    [Display(Name="قیمت (ریال)")]
    public int Price { get; set; }
    
    [Display(Name="توضیحات اضافی")]
    public string? AdditionalInfo { get; set; }
    
    [Display(Name="طول مدت پلن")]
    public PlanLength PlanLength { get; set; }
}