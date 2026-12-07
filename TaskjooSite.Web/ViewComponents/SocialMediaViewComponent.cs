using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.ViewComponents;

public class SocialMediaViewComponent(ISocialMediaService socialNetworkService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await socialNetworkService.GetAllAsync();
        return View("SocialMedia", model.Value);
    }
}