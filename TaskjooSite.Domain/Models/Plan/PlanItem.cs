using System.ComponentModel.DataAnnotations.Schema;
using TaskjooSite.Domain.Enums.Plan;
using TaskjooSite.Domain.Models.Common;
using TaskjooSite.Domain.Models.Discount;

namespace TaskjooSite.Domain.Models.Plan;

public class PlanItem:BaseEntity
{
    public byte CountOfUsers { get; set; }
    public byte CountOfGiftUsers { get; set; }
    public int Price { get; set; }
    public string AllocatedSpace { get; set; }
    public string? AdditionalInfo { get; set; }
    public int PlanId { get; set; }
    
    public PlanLength PlanLength { get; set; }

    #region Relations

    [ForeignKey(nameof(PlanId))]
    public Plan Plan { get; set; }

    public ICollection<PlanItemOptionOfSoftware> OptionsOfItem{ get; set; }
    public ICollection<DiscountPlanItemMapping> DiscountPlanItemMappings { get; set; }


    #endregion   
}