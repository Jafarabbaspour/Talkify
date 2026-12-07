using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.ViewModels.Admin.SocialNetwork;
using TaskjooSite.Domain.ViewModels.Customer;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.CustomerManagement)]
public class CustomerController(ICustomerService customerService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.CustomerList)]
    public async Task<IActionResult> List(AdminFilterCustomerViewModel filter)
    {
        var result = await customerService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateCustomer)]
    public IActionResult Create() =>
        PartialView("_Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateCustomer)]
    public async Task<IActionResult> Create(CreateCustomerViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await customerService.CreateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateCustomer)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await customerService.FillModelForUpdateAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateCustomer)]
    public async Task<IActionResult> Update(UpdateCustomerViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await customerService.UpdateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverCustomer)]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await customerService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}