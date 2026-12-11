using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.Controllers;

public class PricingController(IPlanService planService) : BaseController
{

    [Route("pricing")]
    public async Task<IActionResult> Index()
    {
        var plans = await planService.ClientSidePlans();
        return View(plans);
    }
    
}