using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.ViewModels.Client.ContactUs;
using TaskjooSite.Domain.ViewModels.Client.Faq;

namespace TaskjooSite.Web.Controllers;

public class HomeController(
    IAboutUsService aboutUsService,
    IFaqService faqService,
    IContactFormService contactFormService,
    ISettingService siteSettingService,
    IContactInformationService contactInformationService
) : BaseController
{
    public IActionResult Index()
    {
        return View();
    }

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
    public async Task<IActionResult> ContactUsForm(ClientCreateContactViewModel contact)
    {
        var result = await contactFormService.CreateAsync(contact);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message);
            return View("ContactUs");
        }

        ShowToasterSuccessMessage(result.Message);

        return RedirectToAction("ContactUs");
    }

    #endregion

    #region Faq

    [Route("faq")]
    public async Task<IActionResult> Faq(ClientFilterFaqViewModel filter)
    {
        var faqs = await faqService.FilterAsync(filter);
        return View(faqs.Value);
    }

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