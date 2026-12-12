using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.SocialNetwork;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.SocialMediaManagement)]
public class SocialMediaController(ISocialMediaService socialMediaService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.SocialMediaList)]
    public async Task<IActionResult> List(AdminFilterSocialMediaViewModel filter)
    {
        var result = await socialMediaService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateSocialMedia)]
    public IActionResult Create() =>
        PartialView("_Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateSocialMedia)]
    public async Task<IActionResult> Create(AdminCreateSocialMediaViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await socialMediaService.CreateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateSocialMedia)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await socialMediaService.FillModelForUpdateAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateSocialMedia)]
    public async Task<IActionResult> Update(AdminSocialMediaUpdateViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await socialMediaService.UpdateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Delete

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverSocialMedia)]
    [RequireAjaxRequest]
    public async Task<IActionResult> Delete(byte id)
    {
        var result = await socialMediaService.DeleteAsync(id);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion
}