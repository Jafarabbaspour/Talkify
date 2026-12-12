using TalkifySite.Web.ActionFilters;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.Role;
using TalkifySite.Domain.ViewModels.License;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.PlanManagement)]

public class PlanController(IPlanService planService) : AdminBaseController
{
    [HttpGet]
    [InvokePermission(PermissionName.PlanList)]
    public async Task<IActionResult> List(AdminFilterPlansViewModel filter)
    {
        var result = await planService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }
    
    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreatePlan)]
    public IActionResult Create() =>
        PartialView("_CreatePartial", new CreatePlanViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreatePlan)]
    public async Task<IActionResult> Create(CreatePlanViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await planService.CreateAsync(viewModel);

        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
    
    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdatePlan)]
    public async Task<IActionResult> Update(short id)
    {
        var result = await planService.FillModelForUpdateAsync(id);
        return result.IsSuccess ? PartialView("_UpdatePartial", result.Value) : BadRequest(result.Message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdatePlan)]
    public async Task<IActionResult> Update(UpdatePlanViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await planService.UpdateAsync(viewModel);

        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverPlan)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await planService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}