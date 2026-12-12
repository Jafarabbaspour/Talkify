using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Admin.Blog;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.BlogManagement)]
public class BlogController(
    IBlogService blogService,
    IBlogCategoryService blogCategoryService
) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.BlogList)]
    public async Task<IActionResult> List(AdminFilterBlogViewModel filter)
    {
        var result = await blogService.FilterAsync(filter);

        return View(result.Value);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateBlog)]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await blogCategoryService.GetAllAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateBlog)]
    public async Task<IActionResult> Create(AdminCreateBlogViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            ViewBag.Categories = await blogCategoryService.GetAllAsync();

            return View(model);
        }

        var result = await blogService.CreateAsync(model);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            ViewBag.Categories = await blogCategoryService.GetAllAsync();

            return View(model);
        }

        ShowToasterSuccessMessage(result.Message);
        return RedirectToAction(nameof(List), new { area = "Admin" });
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateBlog)]
    public async Task<IActionResult> Update(int id, int? page)
    {
        var result = await blogService.FillModelForUpdateAsync(id);
        ViewBag.Page = page;
        ViewBag.Categories = await blogCategoryService.GetAllAsync();

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            ViewBag.Categories = await blogCategoryService.GetAllAsync();

            return RedirectToAction(nameof(List), new { area = "Admin" });
        }

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateBlog)]
    public async Task<IActionResult> Update(AdminUpdateBlogViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            ViewBag.Categories = await blogCategoryService.GetAllAsync();
            return View(model);
        }

        var result = await blogService.UpdateAsync(model);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            ViewBag.Categories = await blogCategoryService.GetAllAsync();

            return View(model);
        }

        ShowToasterSuccessMessage(result.Message);
        return RedirectToAction(nameof(List), new { area = "Admin" });
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverBlog)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(int id)
    {
        var result = await blogService.DeleteOrRecoverAsync(id);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion
    
    #region ُShowBlogInSoftwareFeaturesSectionInMainPage

    [HttpGet]
    [InvokePermission(PermissionName.UpdateBlog)]
    public async Task<IActionResult> ShowBlogInSoftwareFeaturesSectionInMainPage(int id)
    {
        var result = await blogService.ShowRemoveBlogInSoftwareFeaturesSectionInMainPage(id);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion 
    
    #region ShowBlogInHelpDeskSectionInMainPage

    [HttpGet]
    [InvokePermission(PermissionName.UpdateBlog)]
    public async Task<IActionResult> ShowBlogInHelpDeskSectionInMainPage(int id)
    {
        var result = await blogService.ShowRemoveBlogInHelpDeskSectionInMainPage(id);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion
}