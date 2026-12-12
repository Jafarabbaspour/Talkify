using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Data.Context;
using TalkifySite.Data.Statics;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Controllers;

/// <summary>Ticket attachments are private: they live outside wwwroot and go to the ticket's owner and to support.</summary>
[Authorize]
public class TicketFileController(TalkifySiteDbContext db) : BaseController
{
    [HttpGet("/content/TicketMessage/{name}")]
    public async Task<IActionResult> Download(string name)
    {
        var userId = User.GetUserId();
        var allowed = await HttpContext.HasPermissionAsync(PermissionName.TicketDetails) ||
                      await db.TicketMessages.AnyAsync(x => x.Attachment == name && !x.IsDeleted && x.Ticket.UserId == userId);

        var path = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "content", "TicketMessage", Path.GetFileName(name));
        if (!allowed || !System.IO.File.Exists(path)) return NotFound();

        Response.Headers.CacheControl = "private, no-store";
        return PhysicalFile(path, "application/octet-stream", Path.GetFileName(path));
    }
}
