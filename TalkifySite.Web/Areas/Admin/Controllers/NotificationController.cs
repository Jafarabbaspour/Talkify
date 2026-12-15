using TalkifySite.Data.Statics;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Notification;
using TalkifySite.Domain.Models.Notification;
using TalkifySite.Domain.ViewModels.Notification;
using TalkifySite.Web.ActionFilters;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.NotificationList)]
public class NotificationController(IAdminNotificationService notificationService) : AdminBaseController
{
    [HttpGet]
    public async Task<IActionResult> List(AdminFilterNotificationsViewModel filter) =>
        View(await notificationService.FilterAsync(filter));

    /// <summary>Content of the header bell.</summary>
    [HttpGet]
    [IgnoreUserActivity] // fetched by the page itself, not by a person
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Dropdown() =>
        PartialView("_Dropdown", await notificationService.GetDropdownAsync());

    /// <summary>Where every notification click goes: marks it read, then shows what it is about.</summary>
    [HttpGet]
    public async Task<IActionResult> Open(int id)
    {
        var notification = await notificationService.OpenAsync(id);

        if (notification is null)
        {
            ShowToasterErrorMessage("اعلان پیدا نشد.");
            return RedirectToAction(nameof(List));
        }

        return RedirectToTarget(notification);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        await notificationService.MarkAllReadAsync();
        return Ok();
    }

    private IActionResult RedirectToTarget(AdminNotification notification) => notification.Type switch
    {
        AdminNotificationType.NewSupportTicket => RedirectToAction("Detail", "Ticket", new { id = notification.SourceId }),
        AdminNotificationType.NewContactMessage => RedirectToAction("Answer", "Contact", new { id = notification.SourceId }),
        AdminNotificationType.NewApiRequest => RedirectToAction("List", "ApiRequest", new { requestId = notification.SourceId }),
        AdminNotificationType.NewPurchase => RedirectToAction("Detail", "Order", new { id = notification.SourceId }),
        AdminNotificationType.NewOfficialInvoiceRequest => RedirectToAction("List", "OfficialInvoice", new { requestId = notification.SourceId }),
        // SourceId is "{conversationId}:{messageId}"
        AdminNotificationType.NewSupportChatMessage => RedirectToAction("Index", "SupportChat",
            new { conversationId = notification.SourceId.Split(':')[0] }),
        _ => RedirectToAction(nameof(List))
    };
}
