using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class MeetingsController(IMeetingService meetings) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index() => View(await meetings.GetUserMeetingsAsync(UserId, null));

    [HttpGet]
    public async Task<IActionResult> New()
    {
        var limits = await meetings.GetLimitsAsync(UserId);
        ViewBag.Limits = limits;
        var model = new CreateMeetingViewModel { Date = DateTime.Today, Time = TimeSpan.FromHours(DateTime.Now.Hour + 1) };
        model.MaxParticipants = Math.Min(model.MaxParticipants, limits.Capacity);
        // the form refuses a value above its own max, so never start it above the plan
        if (limits.MaxMinutes > 0) model.DurationMinutes = Math.Min(model.DurationMinutes, limits.MaxMinutes);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> New(CreateMeetingViewModel model)
    {
        if (model.Type != MeetingType.Instant && !ModelState.IsValid || string.IsNullOrWhiteSpace(model.Title))
        {
            ViewBag.Limits = await meetings.GetLimitsAsync(UserId);
            return View(model);
        }

        var result = await meetings.CreateAsync(UserId, model);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message!);
            ViewBag.Limits = await meetings.GetLimitsAsync(UserId);
            return View(model);
        }

        // An instant meeting opens its room right away; a scheduled one goes to its details.
        if (model.Type == MeetingType.Instant) return Redirect($"/m/{result.Value}");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await meetings.GetForEditAsync(UserId, id);
        if (model is null) return NotFound();
        ViewBag.Limits = await meetings.GetLimitsAsync(UserId);
        ViewBag.Id = id;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, CreateMeetingViewModel model)
    {
        var result = ModelState.IsValid ? await meetings.UpdateAsync(UserId, id, model) : null;
        if (result is { IsSuccess: true })
        {
            ShowToasterSuccessMessage("جلسه به‌روز شد.");
            return RedirectToAction(nameof(Details), new { id });
        }
        if (result is not null) ShowToasterErrorMessage(result.Message!);
        ViewBag.Limits = await meetings.GetLimitsAsync(UserId);
        ViewBag.Id = id;
        return View(model);
    }

    /// <summary>One click: a meeting with the plan's defaults, then straight to the lobby.</summary>
    [HttpPost]
    public async Task<IActionResult> Instant()
    {
        var limits = await meetings.GetLimitsAsync(UserId);
        var result = await meetings.CreateAsync(UserId, new CreateMeetingViewModel
        {
            Title = "جلسه فوری", Type = MeetingType.Instant, MaxParticipants = limits.Capacity,
            WaitingRoom = true, AllowShare = true
        });
        return result.IsFailure ? RedirectToAction(nameof(Index)) : Redirect($"/m/{result.Value}");
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await meetings.GetDetailsAsync(UserId, id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await meetings.CancelAsync(UserId, id);
        if (result.IsFailure) ShowToasterErrorMessage(result.Message!); else ShowToasterSuccessMessage("جلسه لغو شد.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await meetings.DeleteAsync(UserId, id);
        if (result.IsFailure) ShowToasterErrorMessage(result.Message!); else ShowToasterSuccessMessage("جلسه حذف شد.");
        return RedirectToAction(nameof(Index));
    }
}
