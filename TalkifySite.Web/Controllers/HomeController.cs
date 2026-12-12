using TalkifySite.Domain.Enums.Captcha;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Client.ContactUs;
using TalkifySite.Domain.ViewModels.Client.Faq;
using TalkifySite.Domain.ViewModels.Subscribe;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Controllers;

public class HomeController(
    IAboutUsService aboutUsService,
    IFaqService faqService,
    IContactFormService contactFormService,
    ISettingService siteSettingService,
    IContactInformationService contactInformationService,
    ISubscribeService subscribeService,
    IFeatureService featureService,
    ICaptchaService captchaService,
    ITargetAudienceService targetAudienceService
) : BaseController
{
    public IActionResult Index()
    {
        return View();
    }

    #region Features and use cases

    [Route("features")]
    public async Task<IActionResult> Features() => View(await featureService.GetAllForSiteAsync());

    [Route("use-cases")]
    public async Task<IActionResult> UseCases() => View(await targetAudienceService.GetAllForSiteAsync());

    #endregion

    #region About

    [Route("about")]
    public async Task<IActionResult> AboutUs()
    {
        var about = await aboutUsService.FillModelForShow(1);
        return View(about.Value);
    }

    #endregion

    #region Contact

    [Route("contact")]
    public async Task<IActionResult> ContactUs()
    {
        var contact = await contactInformationService.GetSiteSideContactInformationAsync();
        var model = new ClientCreateContactViewModel
        {
            ContactInformation = contact
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.ContactForm)]
    public async Task<IActionResult> ContactUsForm(ClientCreateContactViewModel contact)
    {
        var captcha = await captchaService.VerifyAsync(CaptchaSection.ContactUs, Request.Form);
        if (captcha.IsFailure)
        {
            ShowToasterErrorMessage(captcha.Message!);
            return await ContactUsViewAsync(contact);
        }

        var result = await contactFormService.CreateAsync(contact);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return await ContactUsViewAsync(contact);
        }

        ShowToasterSuccessMessage(result.Message);

        return RedirectToAction("ContactUs");
    }

    /// <summary>The page again, with what the visitor typed and the contact details beside it.</summary>
    private async Task<IActionResult> ContactUsViewAsync(ClientCreateContactViewModel contact)
    {
        contact.ContactInformation = await contactInformationService.GetSiteSideContactInformationAsync();
        return View("ContactUs", contact);
    }

    #endregion

    #region Newsletter

    [HttpPost("subscribe")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.Subscribe)]
    public async Task<IActionResult> Subscribe(AddSubscriberViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.Values.SelectMany(x => x.Errors).First().ErrorMessage);
            return RedirectToRefererUrl();
        }

        var result = await subscribeService.AddAsync(model);
        if (result.IsFailure)
            ShowToasterErrorMessage(result.Message);
        else
            ShowToasterSuccessMessage(result.Message);

        return RedirectToRefererUrl();
    }

    #endregion

    #region Faq

    [Route("faq")]
    public async Task<IActionResult> Faq(ClientFilterFaqViewModel filter)
    {
        // the page searches in the browser, so it needs every question
        filter.TakeEntity = int.MaxValue;
        var faqs = await faqService.FilterAsync(filter);
        return View(faqs.Value);
    }

    #endregion
    
    #region Privacy

    [Route("privacy")]
    public async Task<IActionResult> Privacy() =>
        (await siteSettingService.GetSiteAsync()).Privacy is { } text ? View("Privacy", text) : NotFound();

    #endregion

    #region Rules

    [Route("rules")]
    public async Task<IActionResult> Rules()
    {
        var rules = await siteSettingService.GetRules();
        ViewBag.Rules = rules.Value;
        return View("Rules", rules.Value);
        
    }

    #endregion

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}