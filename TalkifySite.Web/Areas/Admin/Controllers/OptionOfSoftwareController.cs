using TalkifySite.Web.ActionFilters;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.Role;
using TalkifySite.Domain.ViewModels.License;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.OptionOfSoftwareManagement)]

public class OptionOfSoftwareController(IOptionOfSoftwareService optionOfSoftwareService) : AdminBaseController
{
    [HttpGet]
    [InvokePermission(PermissionName.OptionOfSoftwareList)]
    public async Task<IActionResult> List(AdminFilterOptionOfSoftwareViewModel filter)
    {
        var result = await optionOfSoftwareService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }
    
    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateOptionOfSoftware)]
    public IActionResult Create() =>
        PartialView("_CreatePartial", new CreateOptionOfSoftwareViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateOptionOfSoftware)]
    public async Task<IActionResult> Create(CreateOptionOfSoftwareViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await optionOfSoftwareService.CreateAsync(viewModel);

        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
    
    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateOptionOfSoftware)]
    public async Task<IActionResult> Update(short id)
    {
        var result = await optionOfSoftwareService.FillModelForUpdateAsync(id);
        return result.IsSuccess ? PartialView("_UpdatePartial", result.Value) : BadRequest(result.Message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateOptionOfSoftware)]
    public async Task<IActionResult> Update(UpdateOptionOfSoftwareViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await optionOfSoftwareService.UpdateAsync(viewModel);

        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverOptionOfSoftware)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await optionOfSoftwareService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}