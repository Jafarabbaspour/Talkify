using TalkifySite.Domain.Enums.Captcha;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.ViewModels.Meeting;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Controllers;

/// <summary>Public page of a webinar: register, then enter when it is live. Attendees only watch; the host enters through the normal /m/{code} lobby.</summary>
[Route("w/{code}")]
[AutoValidateAntiforgeryToken]
public class WebinarController(IWebinarService webinars, ICaptchaService captchaService) : BaseController
{
    private int? UserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    private static string TicketCookie(string code) => $"tkw_{code}";
    private Guid? Ticket(string code) => Guid.TryParse(Request.Cookies[TicketCookie(code)], out var k) ? k : null;

    [HttpGet("")]
    public async Task<IActionResult> Index(string code)
    {
        var model = await webinars.GetPublicAsync(code, Ticket(code));
        if (model is null) return NotFound();
        ViewBag.Form = new WebinarRegisterViewModel();
        return View(model);
    }

    [HttpPost("register")]
    [EnableRateLimiting(SecurityExtensions.MeetingJoin)]
    public async Task<IActionResult> Register(string code, WebinarRegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage);
            return RedirectToAction(nameof(Index), new { code });
        }
        // before the service: registering sends an SMS
        var captcha = await captchaService.VerifyAsync(CaptchaSection.Webinar, Request.Form);
        if (captcha.IsFailure)
        {
            ShowToasterErrorMessage(captcha.Message!);
            return RedirectToAction(nameof(Index), new { code });
        }

        var result = await webinars.RegisterAsync(code, model);
        if (result.IsFailure) { ShowToasterErrorMessage(result.Message!); return RedirectToAction(nameof(Index), new { code }); }

        Response.Cookies.Append(TicketCookie(code), result.Value.ToString(), new CookieOptions
        {
            HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, MaxAge = TimeSpan.FromDays(30), Path = $"/w/{code}"
        });
        ShowToasterSuccessMessage("ثبت‌نام شما انجام شد.");
        return RedirectToAction(nameof(Index), new { code });
    }

    [HttpGet("state")]
    public async Task<IActionResult> State(string code)
    {
        var model = await webinars.GetPublicAsync(code, null);
        return model is null ? NotFound() : Json(new { live = model.Status == MeetingStatus.Live, ended = model.Status is MeetingStatus.Ended or MeetingStatus.Canceled });
    }

    [HttpPost("enter")]
    [EnableRateLimiting(SecurityExtensions.MeetingJoin)]
    public async Task<IActionResult> Enter(string code)
    {
        if (Ticket(code) is not { } ticket) return RedirectToAction(nameof(Index), new { code });
        Guid? existing = Guid.TryParse(Request.Cookies[$"tkp_{code}"], out var k) ? k : null;
        var result = await webinars.EnterAsync(code, ticket, UserId, existing);
        if (result.IsFailure) { ShowToasterErrorMessage(result.Message!); return RedirectToAction(nameof(Index), new { code }); }

        Response.Cookies.Append($"tkp_{code}", result.Value.ToString(), new CookieOptions
        {
            HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, MaxAge = TimeSpan.FromHours(12), Path = $"/m/{code}"
        });
        return Redirect($"/m/{code}/room");
    }
}
