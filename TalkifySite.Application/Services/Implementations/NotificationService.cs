using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Implementations;

public class NotificationService(INotificationRepository notifications) : INotificationService
{
    public async Task CreateAsync(int userId, NotificationType type, string title, string? body = null, string? link = null)
    {
        // Only an in-site path may be stored, so a notification can never send the user to another website.
        if (link != null && (!link.StartsWith('/') || link.StartsWith("//") || link.Contains('\\'))) link = null;
        await notifications.InsertAsync(new Notification
        {
            UserId = userId, Type = type, Title = Cut(title, 200), Body = body is null ? null : Cut(body, 500), Link = link
        });
        await notifications.SaveChangesAsync();
    }

    public async Task<List<NotificationItemViewModel>> ListAsync(int userId, NotificationType? type) =>
        (await notifications.GetAllAsync(x => x.UserId == userId && !x.IsDeleted && (type == null || x.Type == type)))
        .OrderByDescending(x => x.CreatedDate).Take(200).Select(Map).ToList();

    public async Task<(int Unread, List<NotificationItemViewModel> Latest)> GetBellAsync(int userId)
    {
        var unread = await notifications.CountAsync(x => x.UserId == userId && !x.IsDeleted && !x.IsRead);
        var latest = (await notifications.GetAllAsync(x => x.UserId == userId && !x.IsDeleted))
            .OrderByDescending(x => x.CreatedDate).Take(4).Select(Map).ToList();
        return (unread, latest);
    }

    public async Task MarkReadAsync(int userId, int id)
    {
        var n = await notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && !x.IsDeleted);
        if (n is null || n.IsRead) return;
        n.IsRead = true;
        await notifications.SaveChangesAsync();
    }

    public async Task MarkAllReadAsync(int userId)
    {
        var unread = await notifications.GetAllAsync(x => x.UserId == userId && !x.IsDeleted && !x.IsRead);
        foreach (var n in unread) n.IsRead = true;
        await notifications.SaveChangesAsync();
    }

    private static string Cut(string s, int max) => s.Length <= max ? s : s[..max];

    private static NotificationItemViewModel Map(Notification n) => new()
    {
        Id = n.Id, Type = n.Type, Title = n.Title, Body = n.Body, Link = n.Link, IsRead = n.IsRead, Date = n.CreatedDate
    };
}
