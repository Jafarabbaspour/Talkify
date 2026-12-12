using TalkifySite.Web.ActionFilters;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.Role;
using TalkifySite.Domain.ViewModels.License;
using TalkifySite.Domain.ViewModels.PlanItem;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.PlanItemManagement)]

public class PlanItemController(IPlanItemService planItemService , IOptionOfSoftwareService optionOfSoftwareService) : AdminBaseController
{
    [HttpGet]
    [InvokePermission(PermissionName.PlanItemList)]
    public async Task<IActionResult> List(AdminFilterPlanItemViewModel filter)
    {
        var result = await planItemService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }
    
    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreatePlanItem)]
    public IActionResult Create(int planId) =>
        PartialView("_CreatePartial", new CreatePlanItemViewModel(){PlanId = planId});

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreatePlanItem)]
    public async Task<IActionResult> Create(CreatePlanItemViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await planItemService.CreateAsync(viewModel);

        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
    
    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdatePlanItem)]
    public async Task<IActionResult> Update(short id)
    {
        var result = await planItemService.FillModelForUpdateAsync(id);
        return result.IsSuccess ? PartialView("_UpdatePartial", result.Value) : BadRequest(result.Message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdatePlanItem)]
    public async Task<IActionResult> Update(UpdatePlanItemViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await planItemService.UpdateAsync(viewModel);

        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverPlanItem)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await planItemService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
    
    #region Set option to plan item

    [InvokePermission(PermissionName.CreateOptionOfPlanItem)]
    [HttpGet]
    public async Task<IActionResult> SetOptionToPlanItem(AdminFilterOptionOfSoftwareViewModel filter, int itemId)
    {
        var result = await optionOfSoftwareService.FilterAsync(filter);
        ViewBag.ItemId = itemId;
        ViewBag.PlanItemOptionIds = await optionOfSoftwareService.GetOptionsIdsJoinByCommaAsync(itemId);
        ViewBag.OptionValues = await optionOfSoftwareService.GetOptionValuesAsync(itemId);
        return PartialView(result.Value);
    }

    [InvokePermission(PermissionName.CreateOptionOfPlanItem)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetOptionToPlanItem(SetOptionToPlanItemViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await optionOfSoftwareService.SetOptionToItemAsync(model);

        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion
}