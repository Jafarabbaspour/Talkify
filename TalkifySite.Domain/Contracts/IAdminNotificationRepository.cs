using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Notification;
using TalkifySite.Domain.ViewModels.Notification;

namespace TalkifySite.Domain.Contracts;

public interface IAdminNotificationRepository : IEfRepository<AdminNotification>
{
    /// <summary>Saves the notification. On failure it is also dropped from the change tracker.</summary>
    Task AddAndSaveAsync(AdminNotification notification);

    /// <summary>Newest first. Support chat rows hold message text, so only admins may include them.</summary>
    Task<List<AdminNotification>> GetLatestAsync(int count);

    /// <summary>Fills one page, newest first.</summary>
    Task PageAsync(AdminFilterNotificationsViewModel filter);
}
