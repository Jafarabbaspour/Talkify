using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Admin.ContactUs;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.ContactUsManagement)]
public class ContactController(IContactFormService contactUsService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.ContactUsList)]
    public async Task<IActionResult> List(AdminFilterContactViewModel filter)
    {
        var model = await contactUsService.FilterAsync(filter);
        return View(model);
    }

    #endregion

    #region Answer

    [HttpGet]
    [InvokePermission(PermissionName.AnswerContactUs)]
    public async Task<IActionResult> Answer(short id, int? page)
    {
        var result = await contactUsService.FillModelForAnswerAsync(id);
        ViewBag.Page = page;
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.AnswerContactUs)]
    public async Task<IActionResult> Answer(AdminAnswerContactMessageViewModel model)
    {
        #region Validaiotn

        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View(model);
        }

        #endregion

        var result = await contactUsService.AnswerAsync(model);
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
    [InvokePermission(PermissionName.DeleteOrRecoverContactUs)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await contactUsService.DeleteOrRecoverAsync(id);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion
}