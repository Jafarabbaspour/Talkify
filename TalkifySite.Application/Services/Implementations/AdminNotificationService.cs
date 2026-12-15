using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Notification;
using TalkifySite.Domain.Models.Contact;
using TalkifySite.Domain.Models.Notification;
using TalkifySite.Domain.Models.Ticket;
using TalkifySite.Domain.ViewModels.Notification;

namespace TalkifySite.Application.Services.Implementations;

public class AdminNotificationService(
    IAdminNotificationRepository notificationRepository,
    IUserRepository userRepository,
    IAdminNotifier adminNotifier,
    ILogger<AdminNotificationService> logger) : IAdminNotificationService
{
    private const int DropdownSize = 15;

    #region Events

    public Task TicketCreatedAsync(Ticket ticket, string message) =>
        PublishAsync(AdminNotificationType.NewSupportTicket, ticket.Id.ToString(), async () => (
            $"تیکت جدید: {ticket.Title}",
            message,
            await AccountNameAsync(ticket.UserId)));

    public Task ContactMessageReceivedAsync(ContactForm contact) =>
        PublishAsync(AdminNotificationType.NewContactMessage, contact.Id.ToString(), () => Task.FromResult((
            $"پیام تماس با ما: {contact.Subject}",
            contact.Text,
            JoinParts(contact.FullName, contact.PhoneNumber, contact.Email))));

    public Task ApiRequestReceivedAsync(Domain.Models.Api.ApiRequest request) =>
        PublishAsync(AdminNotificationType.NewApiRequest, request.Id.ToString(), async () => (
            $"درخواست وب‌سرویس: {request.Plan.GetEnumName()}",
            request.UserDescription,
            request.UserId is { } userId ? await AccountNameAsync(userId) : request.Mobile));

    public Task OfficialInvoiceRequestedAsync(Domain.Models.Order.OfficialInvoice invoice, string trackingCode) =>
        PublishAsync(AdminNotificationType.NewOfficialInvoiceRequest, invoice.Id.ToString(), async () => (
            "درخواست فاکتور رسمی",
            $"سفارش {trackingCode} - مبلغ پرداختی {invoice.Amount:#,0} تومان",
            await AccountNameAsync(invoice.UserId)));

    public Task PurchaseCompletedAsync(Domain.Models.Order.Order order) =>
        PublishAsync(AdminNotificationType.NewPurchase, order.Id.ToString(), async () => (
            "خرید جدید",
            $"{order.PlanTitle} ({order.LengthTitle}) - مبلغ {order.FinalAmount:#,0} تومان - کد پیگیری {order.TrackingCode}",
            await AccountNameAsync(order.UserId)));

    public Task SupportMessageReceivedAsync(int conversationId, int messageId, int? userId, string preview) =>
        PublishAsync(AdminNotificationType.NewSupportChatMessage, $"{conversationId}:{messageId}", async () => (
            "پیام جدید در گفت‌وگوی پشتیبانی",
            preview,
            userId is null ? $"مهمان {conversationId}" : await AccountNameAsync(userId.Value)));

    public async Task SupportConversationReadAsync(int conversationId)
    {
        try
        {
            var prefix = $"{conversationId}:";
            Expression<Func<AdminNotification, bool>> unread = x =>
                !x.IsRead && x.Type == AdminNotificationType.NewSupportChatMessage && x.SourceId.StartsWith(prefix);

            if (!await notificationRepository.AnyAsync(unread))
                return;

            var now = DateTime.Now;
            await notificationRepository.ExecuteUpdateAsync(
                unread,
                x => x.SetProperty(n => n.IsRead, true).SetProperty(n => n.ReadAt, now));
            await adminNotifier.NotificationsChangedAsync();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Marking support notifications of {ConversationId} read failed", conversationId);
        }
    }

    #endregion

    #region Admin

    public async Task<AdminNotificationDropdownViewModel> GetDropdownAsync() => new()
    {
        Items = await notificationRepository.GetLatestAsync(DropdownSize),
        UnreadCount = await notificationRepository.CountAsync(x => !x.IsRead && !x.IsDeleted)
    };

    public async Task<AdminFilterNotificationsViewModel> FilterAsync(AdminFilterNotificationsViewModel filter)
    {
        await notificationRepository.PageAsync(filter);
        return filter;
    }

    public async Task<AdminNotification?> OpenAsync(int id)
    {
        var notification = await notificationRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (notification is null || notification.IsRead)
            return notification;

        notification.IsRead = true;
        notification.ReadAt = DateTime.Now;
        notificationRepository.Update(notification);
        await notificationRepository.SaveChangesAsync();
        await adminNotifier.NotificationsChangedAsync();

        return notification;
    }

    public async Task MarkAllReadAsync()
    {
        var now = DateTime.Now;
        await notificationRepository.ExecuteUpdateAsync(
            x => !x.IsRead,
            x => x.SetProperty(n => n.IsRead, true).SetProperty(n => n.ReadAt, now));
        await adminNotifier.NotificationsChangedAsync();
    }

    #endregion

    private async Task PublishAsync(
        AdminNotificationType type,
        string sourceId,
        Func<Task<(string Title, string Message, string Sender)>> build)
    {
        try
        {
            if (await notificationRepository.AnyAsync(x => x.Type == type && x.SourceId == sourceId))
                return;

            var (title, message, sender) = await build();

            await notificationRepository.AddAndSaveAsync(new AdminNotification
            {
                Type = type,
                SourceId = sourceId,
                Title = Cut(title, AdminNotification.TitleMaxLength),
                Message = Cut(message, AdminNotification.MessageMaxLength),
                Sender = Cut(sender, AdminNotification.SenderMaxLength)
            });

            await adminNotifier.NotificationsChangedAsync();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Admin notification {Type} for {SourceId} failed", type, sourceId);
        }
    }

    private async Task<string> AccountNameAsync(int userId)
    {
        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == userId);
        var name = JoinParts($"{user?.FirstName} {user?.LastName}".Trim(), user?.Mobile);
        return name.Length > 0 ? name : $"کاربر {userId}";
    }

    private static string JoinParts(params string?[] parts) =>
        string.Join(" - ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));

    private static string Cut(string? text, int max)
    {
        text = (text ?? "").Trim();
        return text.Length <= max ? text : text[..(max - 1)] + "…";
    }
}
