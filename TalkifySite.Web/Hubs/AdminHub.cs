using TalkifySite.Data.Statics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Hubs;

/// <summary>
/// Live "something changed" pings for the admin notification center. Payloads carry no data:
/// pages read the details from the admin area.
/// </summary>
[Authorize]
public class AdminHub : Hub
{
    private const string AdminsGroup = "admins";

    public override async Task OnConnectedAsync()
    {
        var http = Context.GetHttpContext();
        if (http is null || !await http.HasPermissionAsync(PermissionName.NotificationList))
        {
            Context.Abort();
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, AdminsGroup);
        await base.OnConnectedAsync();
    }

    public sealed class Notifier(IHubContext<AdminHub> hub) : IAdminNotifier
    {
        public Task NotificationsChangedAsync() =>
            hub.Clients.Group(AdminsGroup).SendAsync("notificationsChanged");
    }
}
