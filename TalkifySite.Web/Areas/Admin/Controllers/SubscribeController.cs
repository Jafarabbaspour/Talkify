using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Admin.SocialNetwork;
using TalkifySite.Domain.ViewModels.Customer;
using TalkifySite.Domain.ViewModels.Subscribe;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.SubscribeList)]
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