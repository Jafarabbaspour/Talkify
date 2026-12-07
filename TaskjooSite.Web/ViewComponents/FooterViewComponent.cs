using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.ViewComponents;

public class FooterViewComponent(
    ISettingService siteSettingService,
    ISocialMediaService socialMediaService,
    IContactInformationService contactInformationService,
    IAboutUsService aboutUsService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var siteLogoImageName = await siteSettingService.SiteLogoAsync();
        ViewData["SiteLogo"] = siteLogoImageName.Value;
        ViewData["FooterContactInfo"] = await contactInformationService.GetFooterContactInfo();
        ViewData["FooterAboutText"] = await aboutUsService.FooterAboutText();
        var socialMedia =await socialMediaService.GetAllAsync();
        ViewData["SocialMedia"] = socialMedia.Value;
        var model = await siteSettingService.GetFooterItems();
        return View("Footer", model.Value);
    }
}