using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class SocialMediaViewComponent(ISocialMediaService socialNetworkService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await socialNetworkService.GetAllAsync();
        return View("SocialMedia", model.Value);
    }
}