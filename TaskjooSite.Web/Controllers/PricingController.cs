using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.Controllers;

public class PricingController(IPlanService planService) : BaseController
{

    [Route("pricing")]
    public async Task<IActionResult> Index()
    {
        var plans = await planService.ClientSidePlans();
        return View(plans);
    }
    
}