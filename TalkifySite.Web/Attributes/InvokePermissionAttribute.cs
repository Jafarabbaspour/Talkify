using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite;

/// <summary>
/// Lets the request in only when one of the user's roles has the permission.
/// On a controller and on its action both are checked, so the user needs both.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class InvokePermissionAttribute(string permissionName) : Attribute, IAsyncAuthorizationFilter
{
    public string PermissionName { get; set; } = permissionName;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.HttpContext.User.Identity?.IsAuthenticated != true)
        {
            context.Result = new ChallengeResult();
            return;
        }

        var permissionService = context.HttpContext.RequestServices.GetRequiredService<IPermissionService>();

        // setting the result is what stops the action from running
        if (!await permissionService.CheckUserPermissionAsync(context.HttpContext.User.GetUserId(), PermissionName))
            context.Result = new ForbidResult();
    }
}
