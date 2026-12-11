using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.License;

public class UpdatePlanViewModel
{
    public int Id { get; set; }
    [Display(Name="عنوان  ")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public string Title { get; set; }
    [Display(Name="نوع پلن")]
    public PlanType Type { get; set; }
    
    [Display(Name="نوع پلن از نظر هزینه")]
    public PricingType PricingType { get; set; }
    
    [Display(Name="توضیح کوتاه زیر عنوان")]
    [MaxLength(300, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? ShortDescription { get; set; }

    [Display(Name="پلن پیشنهادی")]
    public bool IsRecommended { get; set; }

    [Display(Name="ویژگی‌های کارت (هر خط یک مورد)")]
    [MaxLength(2000, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? Highlights { get; set; }

    [Display(Name="فایل svg آیکن پلن")]
    public string? PlanIcon { get; set; }
    
}