using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.Extensions;

public static class SiteAdmin
{
    /// <summary>A signed-in user with any role. Gets into the admin area; each page then asks for its permission.</summary>
    public static async Task<bool> IsSiteAdminAsync(this HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return false;

        return await context.RequestServices.GetRequiredService<IRoleService>()
            .IsUserAdminAsync(context.User.GetUserId());
    }

    /// <summary>The same check as <see cref="InvokePermissionAttribute"/>, for code outside admin actions.</summary>
    public static async Task<bool> HasPermissionAsync(this HttpContext context, string permissionName) =>
        context.User.Identity?.IsAuthenticated == true &&
        await context.RequestServices.GetRequiredService<IPermissionService>()
            .CheckUserPermissionAsync(context.User.GetUserId(), permissionName);
}
