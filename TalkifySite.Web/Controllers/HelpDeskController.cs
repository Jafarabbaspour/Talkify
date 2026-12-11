using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Client.Blog;

namespace TalkifySite.Web.Controllers;

public class HelpDeskController(IBlogService blogService , IBlogCategoryService blogCategoryService) : BaseController
{

    [Route("help-desk")]
    public async Task<IActionResult> Index(ClientFilterBlogViewModel filter)
    {
        filter.TakeEntity=int.MaxValue;
        
        ViewBag.Categories = await blogCategoryService.GetAllHelpDeskCategories();
        
        var blogs = await blogService.FilterHelpDeskAsync(filter);
        return View(blogs);
    }

    [Route("help-desk/{slug}")]

    public async Task<IActionResult> Details(string slug)
    {
        var blog = await blogService.GetBySlugAsync(slug);
        return View(blog.Value);
    }

}