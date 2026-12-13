using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Models.Common;
using TalkifySite.Domain.Models.Discount;

namespace TalkifySite.Domain.Models.Plan;

public class Plan:BaseEntity
{
    public string Title { get; set; }
    public PlanType Type { get; set; }
    public PlanProduct Product { get; set; }
    public bool IsFree { get; set; }
    
    public string? PlanIcon { get; set; }
    public string? ShortDescription { get; set; }
    public bool IsRecommended { get; set; }
    /// <summary>Bullet lines of the pricing card, one per line.</summary>
    public string? Highlights { get; set; }

    #region Relations

    public ICollection<PlanItem> PlanItems { get; set; }
    public ICollection<DiscountPlanMapping> DiscountPlanMappings { get; set; }


    #endregion
}