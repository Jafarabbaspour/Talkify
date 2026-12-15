namespace TalkifySite.Domain.Enums.Notification;

// the numbers are stored in the database
public enum AdminNotificationType
{
    NewSupportTicket = 2,
    NewContactMessage = 3,
    NewPurchase = 4,
    NewSupportChatMessage = 6,
    NewApiRequest = 7,
    NewOfficialInvoiceRequest = 8
}
