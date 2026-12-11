using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Interfaces;

public interface INotificationService
{
    /// <summary>Adds a notification for a user and saves. The link must be a path inside this site.</summary>
    Task CreateAsync(int userId, NotificationType type, string title, string? body = null, string? link = null);
    Task<List<NotificationItemViewModel>> ListAsync(int userId, NotificationType? type);
    /// <summary>The bell in the panel header: unread count and the latest few.</summary>
    Task<(int Unread, List<NotificationItemViewModel> Latest)> GetBellAsync(int userId);
    Task MarkReadAsync(int userId, int id);
    Task MarkAllReadAsync(int userId);
}
