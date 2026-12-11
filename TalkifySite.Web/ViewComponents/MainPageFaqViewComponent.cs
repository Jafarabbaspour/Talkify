using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Client.Faq;

namespace TalkifySite.Web.ViewComponents;

public class MainPageFaqViewComponent(IFaqService faqService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var faqs = await faqService.FilterAsync(new ClientFilterFaqViewModel { TakeEntity = 5 });
        return View("MainPageFaq", faqs.Value.Entities?.ToList() ?? []);
    }
}
