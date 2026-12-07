using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.ViewModels.SmsProvider;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.SmsProviderManagement)]
public class SmsProviderController(ISmsProviderService smsProviderService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.SmsProviderList)]
    public async Task<IActionResult> List(AdminFilterSmsProviderViewModel filter)
    {
        var result = await smsProviderService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    
    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateSmsProvider)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await smsProviderService.FillModelForEditAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateSmsProvider)]
    public async Task<IActionResult> Update(AdminSideUpdateSmsProviderViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await smsProviderService.UpdateProviderAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }
    
    #endregion
}