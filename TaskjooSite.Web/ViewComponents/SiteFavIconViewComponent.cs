using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.ViewComponents;

public class SiteFavIconViewComponent(ISettingService siteSettingService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        // var siteFavIconNameViewModel = await siteSettingService.SiteFavIconAsync();
        // ViewData["SiteFavIConName"] = siteFavIconNameViewModel.Value;
        return View("SiteFavIcon");
    }
}