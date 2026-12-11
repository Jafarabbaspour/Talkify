using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class MainPageSoftwareFeaturesViewComponent(IBlogService blogService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var blogs = await blogService.GetMainPageSoftwareFeaturesSectionBlogs();
        return View("MainPageSoftwareFeatures", blogs);
    }
}