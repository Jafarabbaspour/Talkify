using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Order;
using TalkifySite.Web.ActionFilters;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.OfficialInvoiceManagement)]
public class OfficialInvoiceController(IOfficialInvoiceService invoices) : AdminBaseController
{
    [HttpGet]
    [InvokePermission(PermissionName.OfficialInvoiceList)]
    public async Task<IActionResult> List(AdminFilterOfficialInvoiceViewModel filter) =>
        AjaxSubstitutionResult(filter, await invoices.FilterAsync(filter));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [InvokePermission(PermissionName.GenerateOfficialInvoice)]
    public async Task<IActionResult> Generate(int id)
    {
        var result = await invoices.GenerateAsync(id);
        if (result.IsSuccess) ShowToasterSuccessMessage(result.Message);
        else ShowToasterErrorMessage(result.Message);
        return RedirectToAction(nameof(List));
    }
}
