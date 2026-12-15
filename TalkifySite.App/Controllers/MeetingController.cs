using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.App.Extensions;

namespace TalkifySite.App.Controllers;

/// <summary>The public side of a meeting: lobby, waiting room, room and the end screen. Anyone with the link may arrive; the server decides who gets a token.</summary>
[Route("m/{code}")]
[AutoValidateAntiforgeryToken]
public class MeetingController(IMeetingService meetings, IRecordingService recordings) : BaseController
{
    private int? UserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    private string CookieName(string code) => $"tkp_{code}";

    private Guid? Key(string code) =>
        Guid.TryParse(Request.Cookies[CookieName(code)], out var key) ? key : null;

    [HttpGet("")]
    public async Task<IActionResult> Lobby(string code)
    {
        var model = await meetings.GetLobbyAsync(code, UserId, User.Identity?.Name);
        if (model is null) return NotFound();
        // Webinar attendees come in through their registration page, never through this lobby.
        if (model.IsWebinar && !model.IsHost) return Redirect($"/w/{code}");
        if (model.Status is Domain.Enums.Meeting.MeetingStatus.Ended or Domain.Enums.Meeting.MeetingStatus.Canceled)
            return RedirectToAction(nameof(Ended), new { code });

        // Already let in from this browser: go straight back to the room.
        if (Key(code) is { } key && (await meetings.GetStateAsync(code, key))?.State == "admitted")
            return RedirectToAction(nameof(Room), new { code });
        return View(model);
    }

    [HttpPost("join")]
    [EnableRateLimiting(SecurityExtensions.MeetingJoin)]
    public async Task<IActionResult> Join(string code, string? name, string? password)
    {
        var result = await meetings.JoinAsync(code, UserId, string.IsNullOrWhiteSpace(name) ? User.Identity?.Name : name, password, Key(code));
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message!);
            return RedirectToAction(nameof(Lobby), new { code });
        }

        Response.Cookies.Append(CookieName(code), result.Value.ToString(), new CookieOptions
        {
            HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, MaxAge = TimeSpan.FromHours(12), Path = $"/m/{code}"
        });
        var state = await meetings.GetStateAsync(code, result.Value);
        return RedirectToAction(state?.State == "admitted" ? nameof(Room) : nameof(Wait), new { code });
    }

    [HttpGet("wait")]
    public async Task<IActionResult> Wait(string code)
    {
        if (Key(code) is not { } key) return RedirectToAction(nameof(Lobby), new { code });
        var state = await meetings.GetStateAsync(code, key);
        if (state is null) return RedirectToAction(nameof(Lobby), new { code });
        if (state.State == "admitted") return RedirectToAction(nameof(Room), new { code });
        ViewBag.Code = code;
        return View();
    }

    [HttpGet("state")]
    public async Task<IActionResult> State(string code)
    {
        if (Key(code) is not { } key) return Unauthorized();
        var state = await meetings.GetStateAsync(code, key);
        return state is null ? Unauthorized() : Json(new { state = state.State, live = state.Live });
    }

    [HttpGet("room")]
    public async Task<IActionResult> Room(string code)
    {
        if (Key(code) is not { } key) return RedirectToAction(nameof(Lobby), new { code });
        var state = await meetings.GetStateAsync(code, key);
        if (state?.State == "ended") return RedirectToAction(nameof(Ended), new { code });

        var model = await meetings.GetRoomAsync(code, key);
        return model is null ? RedirectToAction(nameof(Wait), new { code }) : View(model);
    }

    [HttpPost("token")]
    [EnableRateLimiting(SecurityExtensions.MeetingToken)]
    public async Task<IActionResult> Token(string code)
    {
        if (Key(code) is not { } key) return Unauthorized();
        var result = await meetings.GetRoomAccessAsync(code, key);
        return result.IsFailure
            ? StatusCode(StatusCodes.Status403Forbidden, new { message = result.Message })
            : Json(new { url = result.Value.Url, token = result.Value.Token, isHost = result.Value.IsHost, name = result.Value.Name, expiresAt = result.Value.ExpiresAt });
    }

    [HttpPost("leave")]
    public async Task<IActionResult> Leave(string code)
    {
        if (Key(code) is { } key) await meetings.LeaveAsync(code, key);
        return NoContent();
    }

    [HttpGet("ended")]
    public IActionResult Ended(string code)
    {
        ViewBag.Code = code;
        ViewBag.LoggedIn = User.Identity?.IsAuthenticated == true;
        return View();
    }

    #region Host only

    [Authorize]
    [HttpGet("waiting")]
    public async Task<IActionResult> Waiting(string code) =>
        Json(await meetings.GetWaitingAsync(code, UserId!.Value));

    [Authorize]
    [HttpPost("admit")]
    public async Task<IActionResult> Admit(string code, int id, bool allow)
    {
        var result = await meetings.AdmitAsync(code, UserId!.Value, id, allow);
        return result.IsFailure ? NotFound(new { message = result.Message }) : NoContent();
    }

    [Authorize]
    [HttpPost("remove")]
    public async Task<IActionResult> Remove(string code, int id)
    {
        var result = await meetings.RemoveParticipantAsync(code, UserId!.Value, id);
        return result.IsFailure ? NotFound(new { message = result.Message }) : NoContent();
    }

    [Authorize]
    [HttpPost("lock")]
    public async Task<IActionResult> Lock(string code, bool locked)
    {
        var result = await meetings.SetLockedAsync(code, UserId!.Value, locked);
        return result.IsFailure ? NotFound(new { message = result.Message }) : Json(new { locked = result.Value });
    }

    /// <summary>Mutes one person (id) or everybody but the host (no id).</summary>
    [Authorize]
    [HttpPost("mute")]
    public async Task<IActionResult> Mute(string code, int? id)
    {
        var result = await meetings.MuteAsync(code, UserId!.Value, id);
        return result.IsFailure ? BadRequest(new { message = result.Message }) : NoContent();
    }

    /// <summary>Closes or opens the chat of one person (id) or of everybody but the host (no id).</summary>
    [Authorize]
    [HttpPost("chat")]
    public async Task<IActionResult> Chat(string code, int? id, bool blocked)
    {
        var result = await meetings.SetChatAsync(code, UserId!.Value, id, blocked);
        return result.IsFailure ? BadRequest(new { message = result.Message }) : NoContent();
    }

    [Authorize]
    [HttpPost("speak")]
    public async Task<IActionResult> Speak(string code, int id, bool allow)
    {
        var result = await meetings.SetSpeakAsync(code, UserId!.Value, id, allow);
        return result.IsFailure ? BadRequest(new { message = result.Message }) : NoContent();
    }

    [Authorize]
    [HttpPost("rec/start")]
    public async Task<IActionResult> RecordingStart(string code)
    {
        var result = await recordings.StartAsync(code, UserId!.Value);
        return result.IsFailure ? BadRequest(new { message = result.Message }) : Json(new { id = result.Value });
    }

    [Authorize]
    [HttpPost("rec/{id:int}/chunk")]
    [RequestSizeLimit(9 * 1024 * 1024)]
    public async Task<IActionResult> RecordingChunk([FromRoute] int id, [FromQuery] long offset)
    {
        var result = await recordings.AppendAsync(UserId!.Value, id, offset, Request.Body);
        return result.IsFailure ? BadRequest(new { message = result.Message }) : NoContent();
    }

    [Authorize]
    [HttpPost("rec/{id:int}/finish")]
    public async Task<IActionResult> RecordingFinish(int id, int seconds)
    {
        var result = await recordings.FinishAsync(UserId!.Value, id, seconds);
        return result.IsFailure ? NotFound(new { message = result.Message }) : NoContent();
    }

    [Authorize]
    [HttpPost("end")]
    public async Task<IActionResult> End(string code)
    {
        var result = await meetings.EndAsync(code, UserId!.Value);
        return result.IsFailure ? NotFound(new { message = result.Message }) : NoContent();
    }

    #endregion
}
