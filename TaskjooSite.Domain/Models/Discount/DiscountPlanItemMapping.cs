using TaskjooSite.Domain.Models.Common;
using TaskjooSite.Domain.Models.Plan;

namespace TaskjooSite.Domain.Models.Discount;

public class DiscountPlanItemMapping : BaseEntity
{
    #region Properties

    public int PlanItemId { get; set; }

    public int DiscountId { get; set; }

    #endregion

    #region Relations

    public PlanItem PlanItem { get; set; }

    public Discount Discount { get; set; }

    #endregion
}