using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.AdminDashboard;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.Admin)]
public class HomeController(IAdminDashboardService dashboardService) : AdminBaseController
{
    [HttpGet]
    public async Task<IActionResult> Index(AdminDashboardFilterViewModel filter) =>
        View(await dashboardService.GetAsync(filter, HttpContext.RequestAborted));
}
