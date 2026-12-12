using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Client.User;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

/// <summary>
/// Change a known password (current one required), or set one with a code sent by SMS to the account's mobile:
/// accounts made by SMS code have no password, and a forgotten one is replaced the same way.
/// Passwords are never logged, echoed back or sanitized (that would change characters such as &lt;).
/// </summary>
[AutoValidateAntiforgeryToken]
public class PasswordController(IUserService users) : UserpanelBaseController
{
    private const string CodeSentKey = "PasswordCodeSent";

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var codeSent = TempData[CodeSentKey] is true;
        return await PageAsync(codeSent ? "set" : null, codeSent);
    }

    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.PasswordChange)]
    public async Task<IActionResult> Change([IgnoreSanitize][Bind(Prefix = "Change")] ClientChangeCurrentPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return await PageAsync("change", false);

        var result = await users.ChangePasswordAsync(UserId, model);
        if (result.IsFailure)
        {
            ModelState.AddModelError("Change.CurrentPassword", result.Message!);
            // without a password the change form is not shown, so the field error would not be seen
            if (!await users.HasPasswordAsync(UserId)) ShowToasterErrorMessage(result.Message!);
            return await PageAsync("change", false);
        }

        // the stamp changed with the hash: this device gets a new sign-in, all others are signed out
        await HttpContext.SignInUserAsync(result.Value);
        ShowToasterSuccessMessage("رمز تغییر کرد. از دستگاه‌های دیگر خارج شدید.");
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Sends a code to the account's own mobile; every call is a paid SMS, so it is rate limited.</summary>
    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.OtpSend)]
    public async Task<IActionResult> SendCode()
    {
        var result = await users.SendConfirmationCodeAsync(UserId);
        if (result.IsFailure)
            ShowToasterErrorMessage(result.Message!);
        else
        {
            ShowToasterSuccessMessage("کد تأیید پیامک شد.");
            TempData[CodeSentKey] = true;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.OtpVerify)]
    public async Task<IActionResult> Set([IgnoreSanitize][Bind(Prefix = "Set")] ClientSetPasswordWithCodeViewModel model)
    {
        if (!ModelState.IsValid)
            return await PageAsync("set", true);

        var result = await users.SetPasswordWithCodeAsync(UserId, model);
        if (result.IsFailure)
        {
            ModelState.AddModelError("Set.Code", result.Message!);
            return await PageAsync("set", true);
        }

        await HttpContext.SignInUserAsync(result.Value);
        ShowToasterSuccessMessage("رمز تعیین شد. حالا با موبایل و رمز هم وارد می‌شوید.");
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> PageAsync(string? activeTab, bool codeSent)
    {
        var user = await users.GetByIdForUserPanelAsync(UserId);
        if (user.IsFailure) return NotFound();

        var model = new ClientPasswordPageViewModel
        {
            HasPassword = await users.HasPasswordAsync(UserId),
            Mobile = user.Value.Mobile
        };

        ViewBag.ActiveTab = model.HasPassword ? activeTab ?? "change" : "set";
        ViewBag.CodeSent = codeSent;
        return View("Index", model);
    }
}
