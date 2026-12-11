using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class ContactsController(IContactService contacts, IMessageService messages) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index(ContactGroup? group, string? q)
    {
        ViewBag.Group = group;
        ViewBag.Query = q;
        return View(await contacts.ListAsync(UserId, group, q));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id = 0)
    {
        if (id == 0) return View(new ContactFormViewModel());
        var model = await contacts.GetAsync(UserId, id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ContactFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await contacts.SaveAsync(UserId, model);
        if (result.IsFailure) { ShowToasterErrorMessage(result.Message!); return View(model); }
        ShowToasterSuccessMessage("مخاطب ذخیره شد.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await contacts.DeleteAsync(UserId, id);
        if (result.IsFailure) ShowToasterErrorMessage(result.Message!); else ShowToasterSuccessMessage("مخاطب حذف شد.");
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Opens a chat with the registered user behind a contact.</summary>
    public async Task<IActionResult> Message(int id)
    {
        var other = await messages.FindUserIdByContactAsync(UserId, id);
        if (other is null) { ShowToasterErrorMessage("این مخاطب هنوز در تاکیفای ثبت‌نام نکرده است."); return RedirectToAction(nameof(Index)); }
        return RedirectToAction("Index", "Messages", new { with = other });
    }
}
