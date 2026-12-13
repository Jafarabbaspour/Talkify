using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.ViewModels.Api;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Controllers;

[Route("api-plans")]
public class ApiPlansController(IApiRequestService apiRequests, ICaptchaService captchaService) : BaseController
{
    [HttpGet("")]
    public IActionResult Index() => View(new ClientApiRequestViewModel());

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.ContactForm)]
    public async Task<IActionResult> Index(ClientApiRequestViewModel model)
    {
        var captcha = await captchaService.VerifyAsync(CaptchaSection.ApiRequest, Request.Form);
        if (captcha.IsFailure)
        {
            ShowToasterErrorMessage(captcha.Message!);
            return View(model);
        }

        if (!ModelState.IsValid) return View(model);

        var result = await apiRequests.CreateAsync(model, User.Identity?.IsAuthenticated == true ? (int?)User.GetUserId() : null);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message!);
            return View(model);
        }

        ShowToasterSuccessMessage("درخواست شما ثبت شد. به‌زودی با شما تماس می‌گیریم.");
        return RedirectToAction(nameof(Index));
    }
}
