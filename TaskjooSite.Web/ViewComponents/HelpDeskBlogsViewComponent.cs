using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.ViewComponents;

public class HelpDeskBlogsViewComponent(IBlogService blogService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(byte categoryId)
    {
        var model = await blogService.GetBlogsByCategoryId(categoryId);
        return View("HelpDeskBlogs", model);
    }
}