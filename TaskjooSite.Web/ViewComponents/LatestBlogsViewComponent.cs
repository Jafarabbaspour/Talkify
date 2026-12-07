using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.ViewComponents;

public class LatestBlogsViewComponent(IBlogService blogService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await blogService.LatestBlogs();
        return View("LatestBlogs", model);
    }
}