using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class HelpDeskBlogsViewComponent(IBlogService blogService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(byte categoryId)
    {
        var model = await blogService.GetBlogsByCategoryId(categoryId);
        return View("HelpDeskBlogs", model);
    }
}