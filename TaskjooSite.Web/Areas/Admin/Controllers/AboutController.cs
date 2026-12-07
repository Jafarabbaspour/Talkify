
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.ViewModels.Admin.AboutUs;
using TaskjooSite.Web.Extensions;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.UpdateAboutUs)]
public class AboutController(IAboutUsService aboutUsService) : AdminBaseController
{
    #region AboutUsInformation

    [HttpGet]
    public async Task<IActionResult> AboutInformation()
    {
        var model = await aboutUsService.FillModelForUpdateAsync(1);

        if (model.IsFailure)
        {
            ShowToasterErrorMessage(model.Message);
            return View();
        }

        return View(model.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AboutInformation(AdminUpdateAboutViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View(model);
        }

        var result = await aboutUsService.UpdateAsync(model);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return View(model);
        }

        ShowToasterSuccessMessage(result.Message);
        return View(model);
    }

    #endregion
}