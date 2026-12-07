
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Extensions;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.ViewModels.Client.User;

namespace TaskjooSite.Web.ViewComponents;

public class HeaderViewComponent(
    ISettingService siteSettingService,
    IUserService userService,
    IJobService jobService,
    ISocialMediaService socialMediaService,
    IContactInformationService contactInformationService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        ClientUserViewModel user = new();

        var siteLogoImageName = await siteSettingService.SiteLogoAsync();

        if (User.Identity.IsAuthenticated)
            user = (await userService.GetByIdForUserPanelAsync(User.GetUserId())).Value;

        ViewData["SiteLogo"] = siteLogoImageName.Value;
        ViewData["IsActivejobExists"] = await jobService.IsActiveJobExistsAsync();
        ViewData["supportNumber"] = await contactInformationService.GetContactSupportNumberAsync();
        var socialMedia =await socialMediaService.GetAllAsync();
        ViewData["SocialMedia"] = socialMedia.Value;

        return View("Header", user);
    }
}