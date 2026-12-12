using TalkifySite.Web.ActionFilters;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
[RequireUserChat]
public class MessagesController(IMessageService messages) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index(int? with)
    {
        ViewBag.Conversations = await messages.ListAsync(UserId);
        if (with is null) return View(null);
        var thread = await messages.OpenAsync(UserId, with.Value);
        if (thread is null) return NotFound();
        return View(thread);
    }

    [HttpGet]
    public async Task<IActionResult> Poll(int with, int after) => Json(await messages.NewSinceAsync(UserId, with, after));

    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.Message)]
    public async Task<IActionResult> Send(int with, string text)
    {
        var r = await messages.SendAsync(UserId, with, text);
        return r.IsFailure ? BadRequest(new { error = r.Message }) : Json(r.Value);
    }
}
