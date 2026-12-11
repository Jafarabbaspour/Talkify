using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class TargetAudienceViewComponent(ITargetAudienceService targetAudienceService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() =>
        View("TargetAudience", await targetAudienceService.GetAllForSiteAsync());
}
