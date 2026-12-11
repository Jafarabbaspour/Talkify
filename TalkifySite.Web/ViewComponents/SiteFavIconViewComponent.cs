using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class SiteFavIconViewComponent(ISettingService siteSettingService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        // var siteFavIconNameViewModel = await siteSettingService.SiteFavIconAsync();
        // ViewData["SiteFavIConName"] = siteFavIconNameViewModel.Value;
        return View("SiteFavIcon");
    }
}