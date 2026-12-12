using TalkifySite.Domain.Enums.Notification;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Notification;

/// <summary>
/// An event the admins must hear about. Shared by all admins (read once = read).
/// (<see cref="Type"/>, <see cref="SourceId"/>) is unique, so one event never notifies twice.
/// </summary>
public class AdminNotification : BaseEntity
{
    public const int TitleMaxLength = 200;
    public const int MessageMaxLength = 500;
    public const int SenderMaxLength = 200;

    public AdminNotificationType Type { get; set; }

    /// <summary>
    /// Id of the ad (Guid), ticket, contact message or order.
    /// Ad report: "{adId}:{reportId}". Support chat message: "{conversationId}:{messageId}".
    /// </summary>
    public string SourceId { get; set; } = null!;

    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string Sender { get; set; } = null!;

    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
}
