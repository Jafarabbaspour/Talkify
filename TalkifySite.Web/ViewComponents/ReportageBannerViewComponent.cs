using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Reportage;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.ViewComponents;

public class ReportageBannerViewComponent(IReportageService reportageService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(ReportagePlacement placement) =>
        View(await reportageService.GetForPlacementAsync(placement, HttpContext.RequestAborted));
}
