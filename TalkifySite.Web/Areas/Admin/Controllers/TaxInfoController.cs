using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Setting;
using TalkifySite.Web.ActionFilters;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.UpdateTaxInfo)]
public class TaxInfoController(ISettingService settings) : AdminBaseController
{
    [HttpGet]
    public async Task<IActionResult> Update() => View(await settings.GetTaxInfoAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(AdminTaxInfoViewModel model)
    {
        var result = ModelState.IsValid ? await settings.UpdateTaxInfoAsync(model) : null;
        if (result is { IsSuccess: true })
        {
            ShowToasterSuccessMessage(result.Message);
            return RedirectToAction(nameof(Update));
        }
        if (result is not null) ShowToasterErrorMessage(result.Message);
        return View(model);
    }
}
