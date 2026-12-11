using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Plan;

public class PlanItemOptionOfSoftware:BaseEntity
{
    public int PlanItemId{ get; set; }
    public int OptionId{ get; set; }
    /// <summary>Cell text in the comparison table. Empty shows a check mark.</summary>
    public string? Value { get; set; }

    #region Navigation

    [ForeignKey(nameof(PlanItemId))]
    public PlanItem PlanItem{ get; set; }
    
    [ForeignKey(nameof(OptionId))]
    public OptionOfSoftware OptionOfSoftware{ get; set; }
    #endregion
}