using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Plan;

public class OptionOfSoftware:BaseEntity
{
    public string Name { get; set; }
    public string? ShortDescription { get; set; }
    public string? AdditionalInfo { get; set; }

    #region Navigation

    public ICollection<PlanItemOptionOfSoftware> PlanItemOptionOfSoftwareMappings{ get; set; }

    #endregion
}