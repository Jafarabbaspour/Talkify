using TalkifySite.Data.Statics;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Implementations;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.ActionFilters;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Areas.Admin.Controllers;

/// <summary>The support chat room. Signed-in admins only.</summary>
[InvokePermission(PermissionName.SupportChat)]
public class SupportChatController(ISupportChatService supportChatService) : AdminBaseController
{
    [HttpGet]
    public IActionResult Index(int? conversationId) => View(conversationId);

    [HttpGet]
    public async Task<IActionResult> Conversations(DateTime? beforeAt, int? beforeId, CancellationToken cancellationToken) =>
        Json(new
        {
            success = true,
            list = await supportChatService.GetConversationsAsync(beforeAt, beforeId, cancellationToken)
        });

    [HttpGet]
    public async Task<IActionResult> Conversation(int conversationId, CancellationToken cancellationToken)
    {
        var item = await supportChatService.GetConversationAsync(conversationId, cancellationToken);
        return Json(new { success = item is not null, item });
    }

    [HttpGet]
    public async Task<IActionResult> Messages(int conversationId, int? beforeId, CancellationToken cancellationToken) =>
        Json(new
        {
            success = true,
            page = await supportChatService.GetMessagesAsync(conversationId, beforeId, cancellationToken)
        });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(SupportChatService.MaxFileBytes + 64 * 1024)]
    public async Task<IActionResult> Send(
        int conversationId,
        [IgnoreSanitize] string? text,
        IFormFile? file,
        IFormFile? voice,
        int? voiceSeconds,
        CancellationToken cancellationToken)
    {
        var result = await supportChatService.SendAsAdminAsync(
            User.GetUserId(), conversationId, text, file, voice, voiceSeconds, cancellationToken);

        return result.IsSuccess
            ? Json(new { success = true, message = result.Value })
            : Json(new { success = false, error = result.Message });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int messageId, [IgnoreSanitize] string? text, CancellationToken cancellationToken)
    {
        var result = await supportChatService.EditAsAdminAsync(User.GetUserId(), messageId, text, cancellationToken);

        return result.IsSuccess
            ? Json(new { success = true, message = result.Value })
            : Json(new { success = false, error = result.Message });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Read(int conversationId, CancellationToken cancellationToken)
    {
        await supportChatService.MarkReadByAdminAsync(conversationId, cancellationToken);
        return Json(new { success = true });
    }
}
