using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.ElectronicSymbol;

public class ElectronicSymbol:BaseEntity<short>
{
    #region Properties

    public string Title { get; set; }

    public string Url { get; set; }
    
    public string Image { get; set; }

    public short Order { get; set; }

    #endregion
}