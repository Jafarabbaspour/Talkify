using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.TargetAudienceManagement)]
public class TargetAudienceController(ITargetAudienceService targetAudienceService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.TargetAudienceList)]
    public async Task<IActionResult> List(AdminFilterTargetAudienceViewModel filter)
    {
        var result = await targetAudienceService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateTargetAudience)]
    public IActionResult Create() =>
        PartialView("_Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateTargetAudience)]
    public async Task<IActionResult> Create(CreateTargetAudienceViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await targetAudienceService.CreateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateTargetAudience)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await targetAudienceService.FillModelForUpdateAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateTargetAudience)]
    public async Task<IActionResult> Update(UpdateTargetAudienceViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await targetAudienceService.UpdateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverTargetAudience)]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await targetAudienceService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}