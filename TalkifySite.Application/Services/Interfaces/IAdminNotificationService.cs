using TalkifySite.Domain.Models.Contact;
using TalkifySite.Domain.Models.Notification;
using TalkifySite.Domain.Models.Ticket;
using TalkifySite.Domain.ViewModels.Notification;

namespace TalkifySite.Application.Services.Interfaces;

/// <summary>The admins' notification center. The event methods never throw: a lost notification must not fail the request behind it.</summary>
public interface IAdminNotificationService
{
    Task TicketCreatedAsync(Ticket ticket, string message);
    Task ContactMessageReceivedAsync(ContactForm contact);
    Task ApiRequestReceivedAsync(TalkifySite.Domain.Models.Api.ApiRequest request);
    Task OfficialInvoiceRequestedAsync(TalkifySite.Domain.Models.Order.OfficialInvoice invoice, string trackingCode);
    Task PurchaseCompletedAsync(Domain.Models.Order.Order order);
    Task SupportMessageReceivedAsync(int conversationId, int messageId, int? userId, string preview);
    Task SupportConversationReadAsync(int conversationId);

    Task<AdminNotificationDropdownViewModel> GetDropdownAsync();
    Task<AdminFilterNotificationsViewModel> FilterAsync(AdminFilterNotificationsViewModel filter);
    Task<AdminNotification?> OpenAsync(int id);
    Task MarkAllReadAsync();
}

/// <summary>Tells open admin pages that the notifications changed (SignalR).</summary>
public interface IAdminNotifier
{
    Task NotificationsChangedAsync();
}
