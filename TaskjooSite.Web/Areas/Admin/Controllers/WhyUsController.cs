using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.ViewModels.Admin.SocialNetwork;
using TaskjooSite.Domain.ViewModels.Customer;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.WhyUsManagement)]
public class WhyUsController(IWhyUsService whyUsService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.WhyUsList)]
    public async Task<IActionResult> List(AdminFilterWhyUsViewModel filter)
    {
        var result = await whyUsService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateWhyUs)]
    public IActionResult Create() =>
        PartialView("_Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateWhyUs)]
    public async Task<IActionResult> Create(CreateWhyUsViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await whyUsService.CreateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateWhyUs)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await whyUsService.FillModelForUpdateAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateWhyUs)]
    public async Task<IActionResult> Update(UpdateWhyUsViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await whyUsService.UpdateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverWhyUs)]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await whyUsService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}