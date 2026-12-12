using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.UserActivity;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.UserActivityManagement)]
public class UserActivityController(IUserActivityService userActivityService) : AdminBaseController
{
    [HttpGet]
    [InvokePermission(PermissionName.UserActivityList)]
    public async Task<IActionResult> List(FilterUserActivityViewModel filter)
    {
        var result = await userActivityService.FilterAsync(filter);
        return View(result.Value);
    }

    [HttpGet]
    [InvokePermission(PermissionName.UserActivityDetail)]
    public async Task<IActionResult> Detail(string id)
    {
        var result = await userActivityService.GetDetailAsync(id);
        if (result.IsFailure)
            return NotFound();

        ViewData["UserName"] = result.Value.UserName;
        return View(result.Value.Activity);
    }
}
