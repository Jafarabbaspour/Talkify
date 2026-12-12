using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkifySite.Application.Extensions;
using TalkifySite.Web.Extensions;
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
        if (blog.IsFailure)
            return NotFound();

        ViewData["Vote"] = await blogService.GetGuideVoteAsync(blog.Value.Id, VoterId, VoterAddress);
        return View(blog.Value);
    }

    [HttpPost("help-desk/{slug}/useful")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.Feedback)]
    public async Task<IActionResult> Useful(string slug, bool value)
    {
        var result = await blogService.VoteGuideAsync(slug, VoterId, VoterAddress, value);
        return result.IsSuccess
            ? RedirectToAction(nameof(Details), null, new { slug }, "useful")
            : NotFound();
    }

    private int? VoterId => User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;

    private string VoterAddress => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

}