using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.App.Controllers;

/// <summary>The fixed link of a permanent room (/r/{slug}); it forwards to the room's current meeting.</summary>
[Route("r/{slug}")]
public class RoomController(IRoomService rooms, IConfiguration configuration) : BaseController
{
    [HttpGet("")]
    public async Task<IActionResult> Open(string slug)
    {
        int? userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
        var result = await rooms.OpenAsync(slug, userId);
        if (result.NeedsLogin) return Redirect($"{configuration["SiteUrl"]}/login?ReturnUrl={Uri.EscapeDataString($"/r/{slug}")}");
        return result.Code is null ? NotFound() : Redirect($"/m/{result.Code}");
    }
}
