
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.AboutUs;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Areas.Admin.Controllers;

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