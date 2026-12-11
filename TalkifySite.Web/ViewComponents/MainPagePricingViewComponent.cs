using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class MainPagePricingViewComponent(IPlanService planService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var plans = (await planService.ClientSidePlans()).ToList();
        return View("MainPagePricing", plans);
    }
}