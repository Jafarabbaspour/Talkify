using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Enums.Discount;

namespace TalkifySite.Domain.ViewModels.Discount;

public class CreateDiscountViewModel
{
    
    [Display(Name="عنوان"), FilterInput]
    [MaxLength(200, ErrorMessage = "عنوان نمی‌تواند بیشتر از 200 کاراکتر باشد")]
    public string? Title { get; set; }
    
    [Display(Name="کد"), FilterInput]
    [MaxLength(30, ErrorMessage = "کد نمی‌تواند بیشتر از 30 کاراکتر باشد")]
    [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "کد تنها می‌تواند شامل حروف و اعداد باشد")]
    public string? Code { get; set; }
    
    [Display(Name="تعداد دفعات استفاده"), FilterInput]
    public int? UsageCount { get; set; }

    [Display(Name="مبلغ"), FilterInput]
    public double? Amount { get; set; }

    [Display(Name="درصد"), FilterInput]
    [Range(1, 100, ErrorMessage = "درصد باید بین 1 و 100 باشد")]
    public int? Percent { get; set; }
    
    [Display(Name=" وضعیت"), FilterInput]
    public DiscountActiveType ActiveType { get; set; }
    
    [Display(Name="تاریخ شروع"), FilterInput]
    public string? StartDateUtc { get; set; }

    [Display(Name="تاریخ اتمام"), FilterInput]
    public string? EndDateUtc { get; set; }
   
}