using TalkifySite.Domain.Enums.SiteAlerts;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.SiteAlerts;

/// <summary>A notice the admin shows at one place of the site or user panel. Soft delete turns it off.</summary>
public class SiteAlert : BaseEntity
{
    public SiteAlertType Type { get; set; }

    /// <summary>Null when the alert is only shown through one of the two "all pages" flags.</summary>
    public SiteAlertDestination? Destination { get; set; }

    /// <summary>Show at every site destination (values below 101).</summary>
    public bool ShowInAllSitePages { get; set; }

    /// <summary>Show at every user panel destination (values from 101).</summary>
    public bool ShowInAllUserpanelPages { get; set; }

    public string Text { get; set; }
}
