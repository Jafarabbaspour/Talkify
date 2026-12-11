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

    public ReportageLocation ReportageLocation { get; set; }

    public ReportageSection ReportageSection { get; set; }

    #endregion
}