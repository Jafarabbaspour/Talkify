using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TalkifySite.Web.ActionFilters;

/// <summary>
/// CSRF protection of actions that change data on a GET, called by admin-confirm.js. jQuery sends this header on
/// same-site ajax; a link, image or form of another site cannot, and a cross-site script would need CORS, which is
/// not enabled. New actions should use POST with [ValidateAntiForgeryToken] instead.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RequireAjaxRequestAttribute : Attribute, IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        if (context.HttpContext.Request.Headers.XRequestedWith != "XMLHttpRequest")
            context.Result = new BadRequestResult();
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}
