using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class WebinarsController(IWebinarService webinars, IMeetingService meetings) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index() => View(await webinars.ListAsync(UserId));

    [HttpGet]
    public async Task<IActionResult> New()
    {
        ViewBag.Limits = await meetings.GetLimitsAsync(UserId);
        return View(new WebinarFormViewModel { Date = DateTime.Today.AddDays(1), Time = TimeSpan.FromHours(17) });
    }

    [HttpPost]
    public async Task<IActionResult> New(WebinarFormViewModel model)
    {
        ViewBag.Limits = await meetings.GetLimitsAsync(UserId);
        if (!ModelState.IsValid) return View(model);
        var result = await webinars.CreateAsync(UserId, model);
        if (result.IsFailure) { ShowToasterErrorMessage(result.Message!); return View(model); }
        ShowToasterSuccessMessage("وبینار ساخته شد. لینک ثبت‌نام را منتشر کنید.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await webinars.GetDetailsAsync(UserId, id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await webinars.CancelAsync(UserId, id);
        if (result.IsFailure) ShowToasterErrorMessage(result.Message!); else ShowToasterSuccessMessage("وبینار لغو شد.");
        return RedirectToAction(nameof(Index));
    }
}
