using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Discount;

public class DiscountPlanMapping : BaseEntity
{
    #region Properties

    public int PlanId { get; set; }

    public int DiscountId { get; set; }

    #endregion

    #region Relations

    public Plan.Plan Plan { get; set; }

    public Discount Discount { get; set; }

    #endregion
}