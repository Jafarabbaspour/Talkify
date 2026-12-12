using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Admin.TicketPriority;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.TicketPriorityManagement)]
public class TicketPriorityController(ITicketPriorityService ticketPriorityService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.TicketPriorityList)]
    public async Task<IActionResult> List(AdminFilterTicketPrioritiesViewModel filter)
    {
        var result = await ticketPriorityService.FilterAsync(filter);
        return AjaxSubstitutionResult(result.Value, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreateTicketPriority)]
    public IActionResult Create() =>
        PartialView("_CreatePartial", new AdminCreateTicketPriorityViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreateTicketPriority)]
    public async Task<IActionResult> Create(AdminCreateTicketPriorityViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await ticketPriorityService.CreateAsync(model);

        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdateTicketPriority)]
    public async Task<IActionResult> Update(short id)
    {
        var result = await ticketPriorityService.FillModelForUpdateAsync(id);

        if (result.IsFailure)
            return BadRequest(result.Message);

        return PartialView("_UpdatePartial", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdateTicketPriority)]
    public async Task<IActionResult> Update(AdminUpdateTicketPriorityViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        var result = await ticketPriorityService.UpdateAsync(model);

        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverTicketPriority)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await ticketPriorityService.DeleteOrRecoverAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}