using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Client.Blog;

namespace TalkifySite.Web.Controllers;

public class BlogController(IBlogService blogService , IBlogCategoryService blogCategoryService) : BaseController
{

    [Route("blog")]
    public async Task<IActionResult> Index(ClientFilterBlogViewModel filter)
    {
        var blogs = await blogService.FilterAsync(filter);
        return View(blogs.Value);
    }

    [Route("blog/{slug}")]

    public async Task<IActionResult> Details(string slug)
    {
        ViewBag.Categories = await blogCategoryService.GetAllBlogCategoriesAsync();

        var blog = await blogService.GetBySlugAsync(slug);
        return View(blog.Value);
    }

}