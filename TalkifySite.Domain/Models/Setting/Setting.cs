using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Setting;

public class Setting:BaseEntity
{
    public string SiteName { get; set; }
    public string Favicon { get; set; }
    public string Logo { get; set; }
    
    public string FooterLogo { get; set; }
    public int? CountOfCustomers { get; set; }
    public string? Slogan { get; set; }
    public string Copyright { get; set; }
    public string Rules { get; set; }
    public string? MainPageImage { get; set; }
    public string? Privacy { get; set; }
    /// <summary>VAT percent offered on the invoice; 0 hides the option.</summary>
    public decimal TaxPercent { get; set; }
    /// <summary>Private messages between users; the support chat is separate and stays on.</summary>
    public bool IsUserChatEnabled { get; set; } = true;

}