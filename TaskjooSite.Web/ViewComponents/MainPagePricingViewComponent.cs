using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.ViewComponents;

public class MainPagePricingViewComponent(IPlanService planService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var plans = await planService.ClientSideMainPagePlans();
        return View("MainPagePricing", plans);
    }
}