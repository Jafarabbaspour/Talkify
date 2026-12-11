using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Discount;

public class Discount:BaseEntity
{
    #region Properties

    public string? Title { get; set; }
    public string? Code { get; set; }

    public int? UsageCount { get; set; }

    public double? Amount { get; set; }

    public int? Percent { get; set; }

    public bool IsActive { get; set; }
    
    public DateTime? StartDateUtc { get; set; }

    public DateTime? EndDateUtc { get; set; }

    #endregion

    #region Relations

    public ICollection<DiscountUserMapping> DiscountUserMappings { get; set; }

    public ICollection<DiscountPlanMapping> DiscountPlanMappings { get; set; }

    public ICollection<DiscountPlanItemMapping> DiscountPlanItemMappings { get; set; }


    #endregion
}