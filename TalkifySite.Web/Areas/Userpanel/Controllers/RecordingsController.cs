using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class RecordingsController(IRecordingService recordings) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        ViewBag.Usage = await recordings.GetUsageAsync(UserId);
        return View(await recordings.ListAsync(UserId));
    }

    /// <summary>Streams the owner's own file with range support so the player can seek. Files are not under wwwroot.</summary>
    [HttpGet]
    public async Task<IActionResult> File(int id, bool download = false)
    {
        var file = await recordings.GetFileAsync(UserId, id);
        if (file is null) return NotFound();
        return PhysicalFile(file.Value.Path, "video/webm", download ? $"{file.Value.Title}.webm" : null, enableRangeProcessing: true);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await recordings.DeleteAsync(UserId, id);
        if (result.IsFailure) ShowToasterErrorMessage(result.Message!); else ShowToasterSuccessMessage("ضبط حذف شد.");
        return RedirectToAction(nameof(Index));
    }
}
