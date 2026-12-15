using TalkifySite.Domain.Enums.Discount;

namespace TalkifySite.Domain.ViewModels.Discount;

public class DiscountViewModel
{
    public int Id { get; set; }
    
    public string? Title { get; set; }
    
    public string? Code { get; set; }
    
    public int? UsageCount { get; set; }

    public double? Amount { get; set; }

    public int? Percent { get; set; }
    
    public bool IsActive { get; set; }

    // plan items can only be narrowed once the discount is tied to plans
    public bool HasPlans { get; set; }
    
    public string? StartDateUtc { get; set; }

    public string? EndDateUtc { get; set; }
}