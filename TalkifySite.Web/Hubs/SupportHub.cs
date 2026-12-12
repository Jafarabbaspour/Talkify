using TalkifySite.Data.Statics;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.SignalR;

namespace TalkifySite.Web.Hubs;

/// <summary>
/// Live channel of the support chat; push only, messages are written through the controllers.
/// Open to anonymous visitors. What a connection hears is decided here from its cookies:
/// "?room=admin" (admins) hears every conversation, anyone else only their own.
/// </summary>
public class SupportHub(ISupportChatService supportChatService) : Hub
{
    private const string AdminsGroup = "support-admins";
    private static string ConversationGroup(int conversationId) => $"support-{conversationId}";

    public override async Task OnConnectedAsync()
    {
        var http = Context.GetHttpContext();
        if (http is null)
        {
            Context.Abort();
            return;
        }

        if (http.Request.Query["room"] == "admin")
        {
            if (!await http.HasPermissionAsync(PermissionName.SupportChat))
            {
                Context.Abort();
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, AdminsGroup);
        }
        else
        {
            // the widget connects only once its conversation exists
            var id = await supportChatService.FindVisitorConversationIdAsync(http.GetSupportVisitor());
            if (id is null)
            {
                Context.Abort();
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, ConversationGroup(id.Value));
        }

        await base.OnConnectedAsync();
    }

    public sealed class Notifier(IHubContext<SupportHub> hub) : ISupportChatNotifier
    {
        public Task PublishAsync(int conversationId, string eventName, object payload, bool adminsOnly = false) =>
            (adminsOnly
                ? hub.Clients.Group(AdminsGroup)
                : hub.Clients.Groups(AdminsGroup, ConversationGroup(conversationId))).SendAsync(eventName, payload);
    }
}
