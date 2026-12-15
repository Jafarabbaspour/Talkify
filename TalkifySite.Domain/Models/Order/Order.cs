using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Common;
using TalkifySite.Domain.Models.Wallet;

namespace TalkifySite.Domain.Models.Order;

/// <summary>One plan purchase. The prices and the plan name are copied at purchase time, so later plan edits never rewrite history.</summary>
public class Order : BaseEntity
{
    public int UserId { get; set; }
    public int PlanItemId { get; set; }
    public string TrackingCode { get; set; } = null!;

    /// <summary>Plan name and length as the buyer saw them.</summary>
    public string PlanTitle { get; set; } = null!;
    public string LengthTitle { get; set; } = null!;

    /// <summary>The plan price before any discount.</summary>
    public decimal PlanPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    /// <summary>VAT percent and amount at purchase time; both 0 when the buyer did not ask for it.</summary>
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    /// <summary>PlanPrice - DiscountAmount + TaxAmount: what left the wallet.</summary>
    public decimal FinalAmount { get; set; }
    public DiscountType DiscountType { get; set; }
    public int? DiscountCodeId { get; set; }

    /// <summary>The plan runs from here; ExpireDate is null for a plan without an end.</summary>
    public DateTime StartDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    /// <summary>The paid-for plan period that this order started.</summary>
    public int? UserPlanId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User.User User { get; set; } = null!;

    [ForeignKey(nameof(PlanItemId))]
    public Plan.PlanItem PlanItem { get; set; } = null!;

    [ForeignKey(nameof(UserPlanId))]
    public Plan.UserPlan? UserPlan { get; set; }

    [ForeignKey(nameof(DiscountCodeId))]
    public Discount.Discount? DiscountCode { get; set; }

    public ICollection<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();
}
