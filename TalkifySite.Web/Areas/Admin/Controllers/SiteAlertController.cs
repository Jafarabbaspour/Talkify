using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.SiteAlerts;
using TalkifySite.Web.ActionFilters;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.SiteAlertManagement)]
public class SiteAlertController(ISiteAlertService siteAlertService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.SiteAlertList)]
    public async Task<IActionResult> List(AdminFilterSiteAlertViewModel filter)
    {
        var result = await siteAlertService.FilterAsync(filter);

        return View(result.Value);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateSiteAlert)]
    public IActionResult Create() => View("Save", new AdminSaveSiteAlertViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateSiteAlert)]
    public async Task<IActionResult> Create(AdminSaveSiteAlertViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View("Save", model);
        }

        var result = await siteAlertService.CreateAsync(model);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return View("Save", model);
        }

        ShowToasterSuccessMessage(result.Message);
        return RedirectToAction(nameof(List), new { area = "Admin" });
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateSiteAlert)]
    public async Task<IActionResult> Update(int id, int? page)
    {
        var result = await siteAlertService.FillModelForUpdateAsync(id);
        ViewBag.Page = page;

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List), new { area = "Admin" });
        }

        return View("Save", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateSiteAlert)]
    public async Task<IActionResult> Update(AdminSaveSiteAlertViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View("Save", model);
        }

        var result = await siteAlertService.UpdateAsync(model);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return View("Save", model);
        }

        ShowToasterSuccessMessage(result.Message);
        return RedirectToAction(nameof(List), new { area = "Admin" });
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverSiteAlert)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(int id)
    {
        var result = await siteAlertService.DeleteOrRecoverAsync(id);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion
}
