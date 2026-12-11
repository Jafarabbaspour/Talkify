using TalkifySite.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Areas.Admin.ViewComponents;

public class AdminSiteLogoViewComponent(ISettingService siteSettingService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(bool isMobile = false)
    {
        var siteLogo = await siteSettingService.SiteLogoAsync();
        ViewData["SiteLogo"] = siteLogo.Value;
        ViewBag.IsMobile = isMobile;
        return View("AdminSiteLogo");
    }
}