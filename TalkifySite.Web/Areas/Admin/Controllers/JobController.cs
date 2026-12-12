using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Admin.Job;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.JobManagement)]
public class JobController
    (
        IJobService jobService,
        IJobFormService jobFormService
        ): AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.JobList)]
    public async Task<IActionResult> List(AdminFilterJobViewModel filter)
    {
        var result = await jobService.FilterAsync(filter);

        return View(result.Value);
    }

    #endregion

    #region Applications

    [HttpGet]
    [InvokePermission(PermissionName.JobApplicationList)]
    public async Task<IActionResult> Applications(AdminFilterJobFormsViewModel filter)
    {
        var result = await jobFormService.FilterJobForm(filter);

        return View(result.Value);
    }

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverJobApplication)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecoverApplication(int id)
    {
        var result = await jobFormService.DeleteOrRecoverAsync(id);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateJob)]
    public IActionResult Create() =>
        View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateJob)]
    public async Task<IActionResult> Create(AdminCreateJobViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View(model);
        }

        var result = await jobService.CreateAsync(model);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return View(model);
        }

        ShowToasterSuccessMessage(result.Message);
        return RedirectToAction(nameof(List), new { area = "Admin" });
    }

    #endregion
    
    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateJob)]
    public async Task<IActionResult> Update(int id, int? page)
    {
        var result = await jobService.FillModelForUpdateAsync(id);
        ViewBag.Page = page;

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List), new { area = "Admin" });
        }

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateJob)]
    public async Task<IActionResult> Update(AdminUpdateJobViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View(model);
        }

        var result = await jobService.UpdateAsync(model);

        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return View(model);
        }

        ShowToasterSuccessMessage(result.Message);
        return RedirectToAction(nameof(List), new { area = "Admin" });
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverJob)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(int id)
    {
        var result = await jobService.DeleteOrRecoverAsync(id);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion
}