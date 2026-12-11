using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class WhyUsViewComponent(IWhyUsService whyUsService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() =>
        View("WhyUs", await whyUsService.GetAllForSiteAsync());
}
