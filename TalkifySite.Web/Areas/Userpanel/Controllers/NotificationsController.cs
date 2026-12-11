using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Meeting;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class NotificationsController(INotificationService notifications) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index(NotificationType? type)
    {
        ViewBag.Type = type;
        return View(await notifications.ListAsync(UserId, type));
    }

    /// <summary>Marks one notification read and follows its in-site link.</summary>
    [HttpGet]
    public async Task<IActionResult> Go(int id, string? to)
    {
        await notifications.MarkReadAsync(UserId, id);
        // The link comes from our own database, but only a path inside the site is ever followed.
        return !string.IsNullOrEmpty(to) && Url.IsLocalUrl(to) ? LocalRedirect(to) : RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ReadAll()
    {
        await notifications.MarkAllReadAsync(UserId);
        return RedirectToAction(nameof(Index));
    }
}
