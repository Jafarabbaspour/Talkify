using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.ViewModels.Client.Blog;

namespace TaskjooSite.Web.ViewComponents;

public class MainPageHelpDeskViewComponent(IBlogService blogService, IBlogCategoryService blogCategoryService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var blogs = await blogService.GetMainPageHelpDesk();
        return View("MainPageHelpDesk", blogs);
    }
}