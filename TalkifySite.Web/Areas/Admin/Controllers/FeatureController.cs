using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.SocialNetwork;
using TalkifySite.Domain.ViewModels.Customer;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.FeatureManagement)]
public class FeatureController(IFeatureService featureService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.FeatureList)]
    public async Task<IActionResult> List(AdminFilterFeatureViewModel filter)
    {
        var result = await featureService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateFeature)]
    public IActionResult Create() =>
        PartialView("_Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateFeature)]
    public async Task<IActionResult> Create(CreateFeatureViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await featureService.CreateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateFeature)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await featureService.FillModelForUpdateAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateFeature)]
    public async Task<IActionResult> Update(UpdateFeatureViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await featureService.UpdateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverFeature)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await featureService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}