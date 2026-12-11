using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Client.UserPreference;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class SettingsController(IUserPreferenceService preferences) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Index(string? tab)
    {
        ViewBag.ActiveTab = tab == "meeting" ? "meeting" : "prefs";
        return View(await preferences.GetAsync(UserId));
    }

    [HttpPost]
    public async Task<IActionResult> General([Bind(Prefix = "General")] ClientGeneralPreferencesViewModel model)
    {
        var result = ModelState.IsValid
            ? await preferences.SaveGeneralAsync(UserId, model)
            : Domain.Shared.Result.Failure(Domain.Shared.ErrorMessages.BadRequestError);

        if (result.IsFailure) ShowToasterErrorMessage(result.Message!); else ShowToasterSuccessMessage(result.Message!);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Meeting([Bind(Prefix = "Meeting")] ClientMeetingDefaultsViewModel model)
    {
        var result = ModelState.IsValid
            ? await preferences.SaveMeetingDefaultsAsync(UserId, model)
            : Domain.Shared.Result.Failure(Domain.Shared.ErrorMessages.BadRequestError);

        if (result.IsFailure) ShowToasterErrorMessage(result.Message!); else ShowToasterSuccessMessage(result.Message!);
        return RedirectToAction(nameof(Index), new { tab = "meeting" });
    }
}
