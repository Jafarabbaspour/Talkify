using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class RoomsController(IRoomService rooms, IMeetingService meetings) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index() => View(await rooms.ListAsync(UserId));

    [HttpGet]
    public async Task<IActionResult> Edit(int id = 0)
    {
        var limits = await meetings.GetLimitsAsync(UserId);
        ViewBag.Limits = limits;
        if (id == 0) return View(new RoomFormViewModel { Capacity = Math.Min(new RoomFormViewModel().Capacity, limits.Capacity) });
        var model = await rooms.GetAsync(UserId, id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(RoomFormViewModel model)
    {
        ViewBag.Limits = await meetings.GetLimitsAsync(UserId);
        if (!ModelState.IsValid) return View(model);
        var result = await rooms.SaveAsync(UserId, model);
        if (result.IsFailure) { ShowToasterErrorMessage(result.Message!); return View(model); }
        ShowToasterSuccessMessage("اتاق ذخیره شد.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await rooms.DeleteAsync(UserId, id);
        if (result.IsFailure) ShowToasterErrorMessage(result.Message!); else ShowToasterSuccessMessage("اتاق حذف شد.");
        return RedirectToAction(nameof(Index));
    }
}
