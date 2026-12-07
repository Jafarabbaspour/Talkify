using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.ViewModels.Admin.SocialNetwork;
using TaskjooSite.Domain.ViewModels.Customer;
using TaskjooSite.Domain.ViewModels.Subscribe;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

public class SubscribeController(ISubscribeService subscribeService) : AdminBaseController
{
    #region List

    [HttpGet]
    public async Task<IActionResult> List(AdminFilterSubscriberViewModel filter)
    {
        var result = await subscribeService.FilterAsync(filter);
        return AjaxSubstitutionResult(filter, result);
    }

    #endregion

   
}