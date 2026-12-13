using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Api;
using TalkifySite.Web.ActionFilters;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.ApiRequestManagement)]
public class ApiRequestController(IApiRequestService apiRequests) : AdminBaseController
{
    [HttpGet]
    [InvokePermission(PermissionName.ApiRequestList)]
    public async Task<IActionResult> List(AdminFilterApiRequestViewModel filter) =>
        AjaxSubstitutionResult(filter, await apiRequests.FilterAsync(filter));

    #region Sms

    [HttpGet]
    [InvokePermission(PermissionName.SendApiRequestSms)]
    public async Task<IActionResult> Sms(int id)
    {
        var result = await apiRequests.FillSmsAsync(id);
        return result.IsSuccess ? PartialView("_Sms", result.Value) : BadRequest(result.Message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.SendApiRequestSms)]
    public async Task<IActionResult> Sms(AdminApiSmsViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState.GetModelErrorsAsString());
        var result = await apiRequests.SendSmsAsync(model);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion

    #region Note

    [HttpGet]
    [InvokePermission(PermissionName.UpdateApiRequest)]
    public async Task<IActionResult> Note(int id)
    {
        var result = await apiRequests.FillNoteAsync(id);
        return result.IsSuccess ? PartialView("_Note", result.Value) : BadRequest(result.Message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateApiRequest)]
    public async Task<IActionResult> Note(AdminApiNoteViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState.GetModelErrorsAsString());
        var result = await apiRequests.SaveNoteAsync(model, User.GetUserId());
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}
