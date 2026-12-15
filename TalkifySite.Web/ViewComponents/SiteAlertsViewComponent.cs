using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.SiteAlerts;
using TalkifySite.Domain.ViewModels.Admin.SiteAlerts;

namespace TalkifySite.Web.ViewComponents;

/// <summary>
/// Shows the admin alerts. Page views pass their destination and get its alerts. The two layouts pass none and
/// get the "all pages" alerts; in the user panel also the ones of the current page.
/// </summary>
public class SiteAlertsViewComponent(ISiteAlertService siteAlertService) : ViewComponent
{
    private static readonly Dictionary<string, SiteAlertDestination> UserpanelPages = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Home/Index"] = SiteAlertDestination.UserpanelDashboard,
        ["Meetings/Index"] = SiteAlertDestination.UserpanelMeetings,
        ["Meetings/New"] = SiteAlertDestination.UserpanelNewMeeting,
        ["Recordings/Index"] = SiteAlertDestination.UserpanelRecordings,
        ["Subscription/Index"] = SiteAlertDestination.UserpanelSubscription,
        ["Subscription/Plans"] = SiteAlertDestination.UserpanelSubscription,
        ["Wallet/Index"] = SiteAlertDestination.UserpanelWallet,
        ["Tickets/Index"] = SiteAlertDestination.UserpanelTickets,
        ["Profile/Index"] = SiteAlertDestination.UserpanelProfile,
        ["Webinars/Index"] = SiteAlertDestination.UserpanelWebinars,
        ["Rooms/Index"] = SiteAlertDestination.UserpanelRooms
    };

    /// <param name="withAllPages">A page that places its own alerts (the home page, under the banner) also asks for the "all pages" ones here.</param>
    public async Task<IViewComponentResult> InvokeAsync(SiteAlertDestination? destination = null, bool withAllPages = false)
    {
        var cancellationToken = HttpContext.RequestAborted;

        if (destination is { } place)
        {
            var placed = await siteAlertService.GetByDestinationAsync(place, cancellationToken);
            if (withAllPages) placed.InsertRange(0, await siteAlertService.GetForAllPagesAsync(false, cancellationToken));
            return View(placed);
        }

        var route = ViewContext.RouteData.Values;
        var isUserpanel = string.Equals(route["area"] as string, "Userpanel", StringComparison.OrdinalIgnoreCase);
        var alerts = await siteAlertService.GetForAllPagesAsync(isUserpanel, cancellationToken);

        if (isUserpanel && UserpanelPages.TryGetValue($"{route["controller"]}/{route["action"]}", out var page))
            alerts.AddRange(await siteAlertService.GetByDestinationAsync(page, cancellationToken));

        return View(alerts);
    }
}
