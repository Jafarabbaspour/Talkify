using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.ViewModels.Admin.SiteSetting;
using TaskjooSite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Data.Statics;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.UpdateSiteSettings)]
public class SettingController(ISettingService siteSettingService) : AdminBaseController
{
    [HttpGet]
    public async Task<IActionResult> UpdateSetting()
    {
        var model = await siteSettingService.FillModelForUpdateAsync(1);
        return View(model.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSetting(AdminSiteSettingUpdateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View(model);
        }
        var result = await siteSettingService.UpdateAsync(model);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(UpdateSetting));
        }

        ShowToasterSuccessMessage(result.Message);
        return RedirectToAction(nameof(UpdateSetting));
    }
}