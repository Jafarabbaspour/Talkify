using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Plan;
using TaskjooSite.Domain.Shared;

namespace TaskjooSite.Domain.ViewModels.License;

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
    
    [Display(Name="فایل svg آیکن پلن")]
    public string? PlanIcon { get; set; }
    
}