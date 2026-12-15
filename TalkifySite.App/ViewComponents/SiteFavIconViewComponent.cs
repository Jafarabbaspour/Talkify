using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.App.ViewComponents;

public class SiteFavIconViewComponent(ISettingService siteSettingService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        return View("SiteFavIcon", (await siteSettingService.GetSiteAsync()).Favicon);
    }
}