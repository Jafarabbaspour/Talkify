using System.ComponentModel.DataAnnotations.Schema;
using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Plan;

public class PlanItemOptionOfSoftware:BaseEntity
{
    public int PlanItemId{ get; set; }
    public int OptionId{ get; set; }

    #region Navigation

    [ForeignKey(nameof(PlanItemId))]
    public PlanItem PlanItem{ get; set; }
    
    [ForeignKey(nameof(OptionId))]
    public OptionOfSoftware OptionOfSoftware{ get; set; }
    #endregion
}