using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Models.Common;
using TalkifySite.Domain.Models.Discount;

namespace TalkifySite.Domain.Models.Plan;

public class PlanItem:BaseEntity
{
    public int CountOfUsers { get; set; }
    public byte CountOfGiftUsers { get; set; }
    public long Price { get; set; }
    public string AllocatedSpace { get; set; }
    /// <summary>Recording storage in MB the plan includes (the number behind AllocatedSpace's text). 0 = none.</summary>
    public int StorageMb { get; set; }
    /// <summary>Longest meeting in minutes. 0 = unlimited.</summary>
    public int MaxMeetingMinutes { get; set; }
    /// <summary>Cameras that may be on at once. 0 = unlimited.</summary>
    public int MaxCameras { get; set; }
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