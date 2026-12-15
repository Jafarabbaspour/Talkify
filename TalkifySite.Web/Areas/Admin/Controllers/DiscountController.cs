using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.User;
using TalkifySite.Domain.ViewModels.Discount;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.DiscountManagement)]
public class DiscountController(
    IDiscountService discountService,
    IUserService userService,
    IPlanService planService,
    IPlanItemService planItemService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.DiscountList)]
    public async Task<IActionResult> List(AdminFilterDiscountViewModel filter)
    {
        var result = await discountService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateDiscount)]
    public IActionResult Create() =>
        PartialView("_Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateDiscount)]
    public async Task<IActionResult> Create(CreateDiscountViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await discountService.CreateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateDiscount)]
    public async Task<IActionResult> Update(int id)
    {
        var result = await discountService.FillModelForUpdateAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateDiscount)]
    public async Task<IActionResult> Update(UpdateDiscountViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await discountService.UpdateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverDiscount)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await discountService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion

    #region Set user to discount

    [HttpGet]
    [InvokePermission(PermissionName.UpdateDiscount)]
    public async Task<IActionResult> SetUserToDiscount(AdminFilterUsersViewModel filter, int itemId)
    {
        if (!await discountService.CheckIfDiscountHasCode(itemId))
            return BadRequest(ErrorMessages.OnlyDiscountsWithCodeCouldHaveRelationWithUser);

        var result = await userService.FilterAsync(filter);
        ViewBag.DiscountId = itemId;
        ViewBag.UserIds = await discountService.GetUserIdsJoinByCommaAsync(itemId);
        return PartialView(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateDiscount)]
    public async Task<IActionResult> SetUserToDiscount(SetUserToDiscountViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await discountService.SetUserToDiscountAsync(model);

        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Set plan to discount

    [HttpGet]
    [InvokePermission(PermissionName.UpdateDiscount)]
    public async Task<IActionResult> SetPlanToDiscount(AdminFilterPlansViewModel filter, int itemId)
    {
        var result = await planService.FilterAsync(filter);
        ViewBag.DiscountId = itemId;
        ViewBag.PlanIds = await discountService.GetPlannsIdsJoinByCommaAsync(itemId);
        return PartialView(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateDiscount)]
    public async Task<IActionResult> SetPlanToDiscount(SetPlanToDiscountViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await discountService.SetPlanToDiscountAsync(model);

        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Set plan item to discount

    [HttpGet]
    [InvokePermission(PermissionName.UpdateDiscount)]
    public async Task<IActionResult> SetPlanItemToDiscount(AdminFilterPlanItemViewModel filter, int itemId)
    {
        var planIds = await discountService.GetPlanIdsAsync(itemId);
        if (planIds.Count == 0) return BadRequest("ابتدا پلن‌های این تخفیف را انتخاب کنید.");

        filter.PlanIds = planIds; // only the types of the discount's plans
        var result = await planItemService.FilterModalAsync(filter);
        ViewBag.DiscountId = itemId;
        ViewBag.PlanItemIds = await discountService.GetPlanItemsIdsJoinByCommaAsync(itemId);
        return PartialView(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateDiscount)]
    public async Task<IActionResult> SetPlanItemToDiscount(SetPlanItemToDiscountViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await discountService.SetPlanItemToDiscountAsync(model);

        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion
}