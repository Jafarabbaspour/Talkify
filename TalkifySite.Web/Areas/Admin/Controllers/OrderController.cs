using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Order;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.OrderManagement)]
public class OrderController(IOrderService orderService) : AdminBaseController
{
    [HttpGet]
    [InvokePermission(PermissionName.OrderList)]
    public async Task<IActionResult> List(AdminFilterOrdersViewModel filter)
    {
        var result = await orderService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    [HttpGet]
    [InvokePermission(PermissionName.OrderList)]
    public async Task<IActionResult> Detail(int id)
    {
        var result = await orderService.GetDetailAsync(id);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return RedirectToAction(nameof(List));
        }
        return View(result.Value);
    }
}
