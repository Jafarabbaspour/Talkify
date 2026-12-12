using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Customer;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.CustomerReviewManagement)]
public class CustomerReviewController(ICustomerReviewService customerReviewService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.CustomerReviewList)]
    public async Task<IActionResult> List(AdminFilterCustomerReviewViewModel filter)
    {
        var result = await customerReviewService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateCustomerReview)]
    public IActionResult Create() =>
        PartialView("_Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateCustomerReview)]
    public async Task<IActionResult> Create(CreateCustomerReviewViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await customerReviewService.CreateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateCustomerReview)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await customerReviewService.FillModelForUpdateAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateCustomerReview)]
    public async Task<IActionResult> Update(UpdateCustomerReviewViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await customerReviewService.UpdateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverCustomerReview)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await customerReviewService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion 
    
    #region ShowInMainPage

    [HttpGet]
    [InvokePermission(PermissionName.UpdateCustomerReview)]
    public async Task<IActionResult> ShowInMainPage(short id)
    {
        var result = await customerReviewService.ShowRemoveInMainPage(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
    
    
}