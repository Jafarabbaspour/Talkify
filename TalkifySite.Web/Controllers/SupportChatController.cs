using TalkifySite.Data.Statics;
using TalkifySite.Application.Services.Implementations;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace TalkifySite.Web.Controllers;

/// <summary>JSON endpoints of the floating support widget; open to anonymous visitors.</summary>
[Route("support-chat")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class SupportChatController(ISupportChatService supportChatService, IAntiforgery antiforgery)
    : Controller
{
    [HttpGet("state")]
    public async Task<IActionResult> State(CancellationToken cancellationToken)
    {
        var state = await supportChatService.GetVisitorStateAsync(HttpContext.GetSupportVisitor(), cancellationToken);

        // handed out here so public pages carry a token only when the widget is used
        var token = antiforgery.GetAndStoreTokens(HttpContext).RequestToken;

        return Json(new { success = true, state.ConversationId, state.Unread, token });
    }

    [HttpGet("messages")]
    public async Task<IActionResult> Messages(int? beforeId, CancellationToken cancellationToken) =>
        Json(new
        {
            success = true,
            page = await supportChatService.GetVisitorMessagesAsync(
                HttpContext.GetSupportVisitor(), beforeId, cancellationToken)
        });

    [HttpPost("send")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.SupportChat)]
    [RequestSizeLimit(SupportChatService.MaxFileBytes + 64 * 1024)]
    public async Task<IActionResult> Send(
        [IgnoreSanitize] string? text,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        var result = await supportChatService.SendAsVisitorAsync(
            HttpContext.EnsureSupportVisitor(), text, file, cancellationToken);

        return result.IsSuccess
            ? Json(new { success = true, message = result.Value })
            : Json(new { success = false, error = result.Message });
    }

    [HttpPost("read")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Read(CancellationToken cancellationToken)
    {
        await supportChatService.MarkReadByVisitorAsync(HttpContext.GetSupportVisitor(), cancellationToken);
        return Json(new { success = true });
    }

    /// <summary>Attachments of both sides: for admins and the conversation's own visitor.</summary>
    [HttpGet("file/{id:int}")]
    public async Task<IActionResult> Attachment(int id, CancellationToken cancellationToken)
    {
        var file = await supportChatService.GetFileAsync(
            id, HttpContext.GetSupportVisitor(), await HttpContext.HasPermissionAsync(PermissionName.SupportChat), cancellationToken);

        if (file is null)
            return NotFound();

        Response.Headers.XContentTypeOptions = "nosniff";

        // voice messages are validated audio and stream with range support so the player can seek
        if (file.VoiceContentType is not null)
            return PhysicalFile(file.Path, file.VoiceContentType, enableRangeProcessing: true);

        // images are our own re-encoded WebP and show inline; everything else only downloads
        return file.IsImage
            ? PhysicalFile(file.Path, "image/webp")
            : PhysicalFile(file.Path, "application/octet-stream", file.DownloadName);
    }
}
