using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.SocialNetwork;
using TalkifySite.Domain.ViewModels.ElectronicSymbol;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.ElectronicSymbolManagement)]
public class ElectronicSymbolController(IElectronicSymbolService electronicSymbolService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.ElectronicSymbolList)]
    public async Task<IActionResult> List(AdminSideFilterElectronicSymbolViewModel filter)
    {
        var result = await electronicSymbolService.AdminSideFilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateElectronicSymbol)]
    public IActionResult Create() =>
        PartialView("_Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateElectronicSymbol)]
    public async Task<IActionResult> Create(AdminSideCreateElectronicSymbolViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await electronicSymbolService.CreateSymbolAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateElectronicSymbol)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await electronicSymbolService.FillModelForEditAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateElectronicSymbol)]
    public async Task<IActionResult> Update(AdminSideUpdateElectronicSymbolViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await electronicSymbolService.UpdateSymbolAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverElectronicSymbol)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await electronicSymbolService.DeleteOrRecoverSymbolAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}