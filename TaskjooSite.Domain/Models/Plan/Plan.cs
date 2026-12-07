using TaskjooSite.Domain.Enums.Plan;
using TaskjooSite.Domain.Models.Common;
using TaskjooSite.Domain.Models.Discount;

namespace TaskjooSite.Domain.Models.Plan;

public class Plan:BaseEntity
{
    public string Title { get; set; }
    public PlanType Type { get; set; }
    public bool IsFree { get; set; }
    
    public string? PlanIcon { get; set; }

    #region Relations

    public ICollection<PlanItem> PlanItems { get; set; }
    public ICollection<DiscountPlanMapping> DiscountPlanMappings { get; set; }


    #endregion
}