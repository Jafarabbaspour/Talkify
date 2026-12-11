using TalkifySite.Domain.Enums.Wallet;

namespace TalkifySite.Domain.ViewModels.Discount;

/// <summary>What one plan item costs a given user right now, and which discount produced the price.</summary>
public class DiscountCalculationViewModel
{
    /// <summary>The plan item price before any discount.</summary>
    public decimal PlanPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount => Math.Max(0, PlanPrice - DiscountAmount);
    public int? DiscountId { get; set; }
    public DiscountType DiscountType { get; set; }
    public string? DiscountTitle { get; set; }
}
