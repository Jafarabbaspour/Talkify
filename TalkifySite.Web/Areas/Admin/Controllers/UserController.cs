using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Shared;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Admin.User;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.UserManagement)]
public class UserController(IUserService userService, IRoleService roleService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.UserList)]
    public async Task<IActionResult> List(AdminFilterUsersViewModel filter)
    {
        var result = await userService.FilterAsync(filter);
        return View(result.Value);
    }

    [HttpGet]
    [InvokePermission(PermissionName.UserList)]
    public async Task<IActionResult> ListPartial(AdminFilterUsersViewModel filter)
    {
        filter.TakeEntity = 5;
        var result = await userService.FilterAsync(filter);
        result.Value.FormId = "filter-users";
        return PartialView("_ListPartial", result.Value);
    }

    #endregion

    #region Detail

    [HttpGet]
    [InvokePermission(PermissionName.UserDetails)]
    public async Task<IActionResult> Detail(int id)
    {
        var result = await userService.GetByIdAsync(id);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return View(result.Value);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateUser)]
    public IActionResult Create() =>
        View();


    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateUser)]
    public async Task<IActionResult> Create(AdminCreateUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View(model);
        }

        var result = await userService.CreateAsync(model);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return View(model);
        }

        ShowToasterSuccessMessage(result.Message);

        return RedirectToAction(nameof(List));
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateUser)]
    public async Task<IActionResult> Update(int id)
    {
        var result = await userService.FillModelForUpdateAsync(id);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return View(result.Value);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateUser)]
    public async Task<IActionResult> Update(AdminUpdateUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View(model);
        }

        // changing a full admin's mobile or password is taking over the account
        if (!await roleService.CanManageUserAsync(User.GetUserId(), model.Id))
        {
            ShowToasterErrorMessage(ErrorMessages.CannotGrantMoreThanOwnError);
            return View(model);
        }

        var result = await userService.UpdateAsync(model);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return View(model);
        }

        ShowToasterSuccessMessage(result.Message);

        return RedirectToAction(nameof(List));
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverUser)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(int id)
    {
        if (!await roleService.CanManageUserAsync(User.GetUserId(), id))
            return BadRequest(ErrorMessages.CannotGrantMoreThanOwnError);

        var result = await userService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}