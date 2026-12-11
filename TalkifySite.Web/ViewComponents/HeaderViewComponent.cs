
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Client.User;

namespace TalkifySite.Web.ViewComponents;

public class HeaderViewComponent(
    ISettingService siteSettingService,
    IUserService userService,
    IJobService jobService,
    ISocialMediaService socialMediaService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        ClientUserViewModel user = new();

        var siteLogoImageName = await siteSettingService.SiteLogoAsync();

        if (User.Identity.IsAuthenticated)
            user = (await userService.GetByIdForUserPanelAsync(User.GetUserId())).Value;

        ViewData["SiteLogo"] = siteLogoImageName.Value;
        ViewData["IsActivejobExists"] = await jobService.IsActiveJobExistsAsync();
        var socialMedia =await socialMediaService.GetAllAsync();
        ViewData["SocialMedia"] = socialMedia.Value;

        return View("Header", user);
    }
}