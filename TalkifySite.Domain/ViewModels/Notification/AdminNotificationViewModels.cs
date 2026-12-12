using TalkifySite.Domain.Models.Notification;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Notification;

public class AdminNotificationDropdownViewModel
{
    public int UnreadCount { get; set; }

    /// <summary>Newest first.</summary>
    public List<AdminNotification> Items { get; set; } = [];
}

public class AdminFilterNotificationsViewModel : BasePaging<AdminNotification>;
