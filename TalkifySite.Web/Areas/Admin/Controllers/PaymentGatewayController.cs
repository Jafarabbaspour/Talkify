using TalkifySite.Web.ActionFilters;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.SocialNetwork;
using TalkifySite.Domain.ViewModels.PaymentGateway;
using TalkifySite.Domain.Enums.PaymentGateway;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.PaymentGatewayManagement)]
public class PaymentGatewayController(IPaymentGatewayService paymentGatewayService) : AdminBaseController
{
    #region List

    [HttpGet]
    [InvokePermission(PermissionName.PaymentGatewayList)]
    public async Task<IActionResult> List(AdminSideFilterPaymentGatewayViewModel filter)
    {
        var result = await paymentGatewayService.AdminFilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

    #region Create

    [HttpGet]
    [InvokePermission(PermissionName.CreatePaymentGateway)]
    public IActionResult Create() =>
        PartialView("_Create",
            new AdminSideCreatePaymentGatewayViewModel { GatewayStatus = GatewayStatus.Other });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.CreatePaymentGateway)]
    public async Task<IActionResult> Create(AdminSideCreatePaymentGatewayViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetModelErrorsAsString());

        #endregion

        var result = await paymentGatewayService.CreateGatewayAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Update

    [HttpGet]
    [InvokePermission(PermissionName.UpdatePaymentGateway)]
    public async Task<IActionResult> Update(byte id)
    {
        var result = await paymentGatewayService.FillModelForEditAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }

        return PartialView("_Update", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdatePaymentGateway)]
    public async Task<IActionResult> Update(AdminSideUpdatePaymentGatewayViewModel model)
    {
        #region Validation

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetModelErrorsAsString());
        }

        #endregion

        var result = await paymentGatewayService.UpdateGatewayAsync(model);
        return result.IsFailure ? BadRequest(result.Message) : Ok(result.Message);
    }

    #endregion

    #region Default / backup

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdatePaymentGateway)]
    public async Task<IActionResult> MarkAsDefault(short id)
    {
        var result = await paymentGatewayService.MarkGatewayAsDefault(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.UpdatePaymentGateway)]
    public async Task<IActionResult> MarkAsBackup(short id)
    {
        var result = await paymentGatewayService.MarkGatewayAsBackup(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion

    #region DeleteOrRecover

    [HttpGet]
    [InvokePermission(PermissionName.DeleteOrRecoverPaymentGateway)]
    [RequireAjaxRequest]
    public async Task<IActionResult> DeleteOrRecover(short id)
    {
        var result = await paymentGatewayService.DeleteOrRecoverGatewayAsync(id);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }

    #endregion
}