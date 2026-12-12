using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.ViewModels.Client.User;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class ProfileController(IUserService users, IMeetingService meetings) : UserpanelBaseController
{
    private const long MaxAvatarBytes = 2 * 1024 * 1024;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await users.FillModelForUserPanelUpdateAsync(UserId);
        if (model.IsFailure) return NotFound();
        return await PageAsync(model.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Index([Bind(nameof(ClientUpdateUserViewModel.FirstName), nameof(ClientUpdateUserViewModel.LastName))] ClientUpdateUserViewModel model)
    {
        // whose profile comes from the sign-in; the mobile number is never changed here
        model.Id = UserId;
        model.FirstName = model.FirstName?.Trim();
        model.LastName = model.LastName?.Trim();

        if (string.IsNullOrWhiteSpace(model.FirstName) && string.IsNullOrWhiteSpace(model.LastName))
            ModelState.AddModelError(nameof(model.FirstName), "نام یا نام خانوادگی را بنویسید.");

        if (!ModelState.IsValid)
        {
            var current = await users.FillModelForUserPanelUpdateAsync(UserId);
            model.Mobile = current.Value?.Mobile;
            return await PageAsync(model);
        }

        var result = await users.UpdateAsync(model);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message!);
            return RedirectToAction(nameof(Index));
        }

        await RefreshSignInAsync();
        ShowToasterSuccessMessage("پروفایل ذخیره شد.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [RequestSizeLimit(MaxAvatarBytes + 64 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxAvatarBytes + 64 * 1024)]
    [EnableRateLimiting(SecurityExtensions.Upload)]
    public async Task<IActionResult> Avatar(IFormFile? avatar)
    {
        if (avatar is null || avatar.Length == 0)
            ShowToasterErrorMessage("تصویری انتخاب نشده است.");
        else if (avatar.Length > MaxAvatarBytes)
            ShowToasterErrorMessage("حجم تصویر باید کمتر از ۲ مگابایت باشد.");
        else
        {
            // the service accepts only jpg, png and webp (checked by content too) and stores a webp copy
            var result = await users.UpdateAvatar(new ClientUpdateUserAvatarViewModel { UserId = UserId, Avatar = avatar });
            if (result.IsFailure) ShowToasterErrorMessage(result.Message!);
            else ShowToasterSuccessMessage("تصویر پروفایل تغییر کرد.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAvatar()
    {
        var result = await users.DeleteAvatar(UserId);
        if (result.IsFailure) ShowToasterErrorMessage(result.Message!);
        else ShowToasterSuccessMessage("تصویر پروفایل حذف شد.");
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> PageAsync(ClientUpdateUserViewModel model)
    {
        var user = await users.GetByIdForUserPanelAsync(UserId);
        if (user.IsFailure) return NotFound();

        ViewBag.User = user.Value;
        ViewBag.HasPassword = await users.HasPasswordAsync(UserId);
        ViewBag.PlanName = (await meetings.GetLimitsAsync(UserId)).PlanName;
        ViewBag.EndedMeetings = (await meetings.GetUserMeetingsAsync(UserId, MeetingStatus.Ended)).Count;
        return View("Index", model);
    }

    /// <summary>The name shown in the panel header comes from the sign-in cookie: renew it after a change.</summary>
    private async Task RefreshSignInAsync()
    {
        var auth = await users.GetAuthenticateUserAsync(UserId);
        if (auth.IsSuccess) await HttpContext.SignInUserAsync(auth.Value);
    }
}
