using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

public class HomeController(IDashboardService dashboard) : UserpanelBaseController
{
    public async Task<IActionResult> Index() =>
        View(await dashboard.GetAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)));
}
