using TalkifySite.Domain.Enums.Reportage;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Reportage;

public class Reportage:BaseEntity<short>
{
    #region Properties

    public string Title { get; set; }
    
    public string Description { get; set; }
    
    public string LinkAddress { get; set; }
    
    public string LinkTitle { get; set; }
    
    public string Image { get; set; }
    
    public DateTime? FromDate { get; set; }
    
    public DateTime? ToDate { get; set; }

    /// <summary>Place of the site that shows the banner. 0 (not chosen) shows nowhere.</summary>
    public ReportagePlacement Placement { get; set; }

    #endregion
}