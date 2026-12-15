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
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.PasswordChange)]
    public async Task<IActionResult> Change([IgnoreSanitize][Bind(Prefix = "Change")] ClientChangeCurrentPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return BackToProfile("change", FirstError());

        var result = await users.ChangePasswordAsync(UserId, model);
        if (result.IsFailure)
            return BackToProfile("change", result.Message);

        // the stamp changed with the hash: this device gets a new sign-in, all others are signed out
        await HttpContext.SignInUserAsync(result.Value);
        ShowToasterSuccessMessage("رمز تغییر کرد. از دستگاه‌های دیگر خارج شدید.");
        return BackToProfile();
    }

    /// <summary>Sends a code to the account's own mobile; every call is a paid SMS, so it is rate limited.</summary>
    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.OtpSend)]
    public async Task<IActionResult> SendCode()
    {
        var result = await users.SendConfirmationCodeAsync(UserId);
        if (result.IsFailure)
            return BackToProfile("set", result.Message);

        ShowToasterSuccessMessage("کد تأیید پیامک شد.");
        TempData["PasswordCodeSent"] = true;
        return BackToProfile("set");
    }

    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.OtpVerify)]
    public async Task<IActionResult> Set([IgnoreSanitize][Bind(Prefix = "Set")] ClientSetPasswordWithCodeViewModel model)
    {
        if (!ModelState.IsValid)
            return CodeFailed(FirstError());

        var result = await users.SetPasswordWithCodeAsync(UserId, model);
        if (result.IsFailure)
            return CodeFailed(result.Message);

        await HttpContext.SignInUserAsync(result.Value);
        ShowToasterSuccessMessage("رمز تعیین شد. حالا با موبایل و رمز هم وارد می‌شوید.");
        return BackToProfile();
    }

    private string FirstError() => ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;

    private IActionResult CodeFailed(string? error)
    {
        TempData["PasswordCodeSent"] = true;
        return BackToProfile("set", error);
    }

    /// <summary>The forms live in a window of the profile page; a tab name opens it again.</summary>
    private IActionResult BackToProfile(string? tab = null, string? error = null)
    {
        if (tab is not null) TempData["PasswordTab"] = tab;
        if (error is not null) TempData["PasswordError"] = error;
        return RedirectToAction("Index", "Profile");
    }
}
