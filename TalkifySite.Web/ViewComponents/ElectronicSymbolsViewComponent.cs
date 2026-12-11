using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class ElectronicSymbolsViewComponent(IElectronicSymbolService electronicSymbolService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() =>
        View("ElectronicSymbols", await electronicSymbolService.GetAllForSiteAsync());
}
