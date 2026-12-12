using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.ViewModels.Client.Job;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Controllers;

public class JobsController(IJobService jobService, IJobFormService jobFormService, ICaptchaService captchaService)
    : BaseController
{
    [HttpGet("jobs")]
    public async Task<IActionResult> Index() => View(await jobService.GetOpenJobsAsync());

    [HttpGet("jobs/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var job = await jobService.GetOpenJobAsync(slug);
        if (job is null)
            return NotFound();

        ViewData["Job"] = job;
        return View(new ClientFillJobFormViewModel());
    }

    [HttpPost("jobs/{slug}")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.JobApplication)]
    public async Task<IActionResult> Apply(string slug, ClientFillJobFormViewModel model)
    {
        var job = await jobService.GetOpenJobAsync(slug);
        if (job is null)
            return NotFound();

        var captcha = await captchaService.VerifyAsync(CaptchaSection.JobApplication, Request.Form);
        if (captcha.IsFailure)
            ShowToasterErrorMessage(captcha.Message!);
        else if (ModelState.IsValid)
        {
            var result = await jobFormService.FillJobFormAsync(slug, model);
            if (result.IsSuccess)
            {
                ShowToasterSuccessMessage(result.Message);
                return RedirectToAction(nameof(Details), new { slug });
            }

            ShowToasterErrorMessage(result.Message);
        }

        ViewData["Job"] = job;
        return View(nameof(Details), model);
    }
}
