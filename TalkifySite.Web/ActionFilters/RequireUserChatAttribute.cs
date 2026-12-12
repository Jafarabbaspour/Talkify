using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ActionFilters;

/// <summary>404 while the admin has private messages between users switched off.</summary>
public sealed class RequireUserChatAttribute : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var settings = context.HttpContext.RequestServices.GetRequiredService<ISettingService>();
        if ((await settings.GetSiteAsync()).IsUserChatEnabled) await next();
        else context.Result = new NotFoundResult();
    }
}
