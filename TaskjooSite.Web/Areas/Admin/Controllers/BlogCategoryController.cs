using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.ViewModels.Admin.SocialNetwork;
using TaskjooSite.Domain.ViewModels.Blog;
using TaskjooSite.Domain.ViewModels.Customer;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.BlogCategoryManagement)]
public class BlogCategoryController(IBlogCategoryService blogCategoryService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.BlogCategoryList)]
    public async Task<IActionResult> List(AdminFilterBlogCategoryViewModel filter)
    {
        var result = await blogCategoryService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateBlogCategory)]
    public IActionResult Create() =>
        PartialView("_Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateBlogCategory)]
    public async Task<IActionResult> Create(AdminSideCreateBlogCategoryViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await blogCategoryService.CreateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateBlogCategory)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await blogCategoryService.FillModelForUpdateAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateBlogCategory)]
    public async Task<IActionResult> Update(AdminSideUpdateBlogCategoryViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await blogCategoryService.UpdateAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverBlogCategory)]
    public async Task<IActionResult> DeleteOrRecover(byte id)
    {
        var result = await blogCategoryService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}