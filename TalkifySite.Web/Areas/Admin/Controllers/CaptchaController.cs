using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Captcha;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.CaptchaManagement)]
public class CaptchaController(ICaptchaService captchaService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.CaptchaList)]
    public async Task<IActionResult> List() => View(await captchaService.GetAllCaptchaAsync());

    #endregion

    #region Update keys

    [HttpGet]
    [InvokePermission(PermissionName.UpdateCaptcha)]
    public async Task<IActionResult> Update(short id)
    {
        var result = await captchaService.FillModelForEditAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message!);
            return RedirectToAction(nameof(List));
        }

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateCaptcha)]
    public async Task<IActionResult> Update(AdminSideUpdateCaptchaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View(model);
        }

        var result = await captchaService.UpdateCaptchaAsync(model);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message!);
            return View(model);
        }

        ShowToasterSuccessMessage(result.Message!);
        return RedirectToAction(nameof(List));
    }

    #endregion

    #region Which form uses which captcha

    [HttpGet]
    [InvokePermission(PermissionName.UpdateCaptchaSetting)]
    public async Task<IActionResult> Settings() => View(await captchaService.FillSettingsForEditAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateCaptchaSetting)]
    public async Task<IActionResult> Settings(AdminSideUpdateCaptchaSettingViewModel model)
    {
        var result = await captchaService.UpdateCaptchaSettingsAsync(model);

        if (result.IsFailure)
            ShowToasterErrorMessage(result.Message!);
        else
            ShowToasterSuccessMessage(result.Message!);

        return RedirectToAction(nameof(Settings));
    }

    #endregion
}
