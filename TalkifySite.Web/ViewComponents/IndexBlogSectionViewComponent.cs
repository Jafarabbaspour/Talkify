using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class IndexBlogSectionViewComponent(IBlogService blogService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await blogService.IndexBlogs();
        return View("IndexBlogSection", model);
    }
}