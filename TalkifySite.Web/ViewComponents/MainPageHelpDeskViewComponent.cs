using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Client.Blog;

namespace TalkifySite.Web.ViewComponents;

public class MainPageHelpDeskViewComponent(IBlogService blogService, IBlogCategoryService blogCategoryService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var blogs = await blogService.GetMainPageHelpDesk();
        return View("MainPageHelpDesk", blogs);
    }
}