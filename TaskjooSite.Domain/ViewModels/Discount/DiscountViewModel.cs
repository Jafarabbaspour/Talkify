using TaskjooSite.Domain.Enums.Discount;

namespace TaskjooSite.Domain.ViewModels.Discount;

public class DiscountViewModel
{
    public int Id { get; set; }
    
    public string? Title { get; set; }
    
    public string? Code { get; set; }
    
    public int? UsageCount { get; set; }

    public double? Amount { get; set; }

    public int? Percent { get; set; }
    
    public bool IsActive { get; set; }
    
    public string? StartDateUtc { get; set; }

    public string? EndDateUtc { get; set; }
}