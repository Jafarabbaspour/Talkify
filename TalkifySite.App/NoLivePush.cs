using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.App;

// The admin and support-chat hubs live in the site; no meeting request pushes to them.
internal sealed class NoLivePush : IAdminNotifier, ISupportChatNotifier
{
    public Task NotificationsChangedAsync() => Task.CompletedTask;
    public Task PublishAsync(int conversationId, string eventName, object payload, bool adminsOnly = false) => Task.CompletedTask;
}
