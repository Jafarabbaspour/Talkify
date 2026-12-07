using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.ViewComponents;

public class MainPageSoftwareFeaturesViewComponent(IBlogService blogService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var blogs = await blogService.GetMainPageSoftwareFeaturesSectionBlogs();
        return View("MainPageSoftwareFeatures", blogs);
    }
}