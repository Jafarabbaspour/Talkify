using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.Helpers.TagHelpers;

/// <summary>
/// Removes the element, together with anything inside it (view components too), when the user lacks the permission.
/// </summary>
[HtmlTargetElement("*", Attributes = AttributeName)]
public class PermissionTagHelper(IPermissionService permissionService) : TagHelper
{
    private const string AttributeName = "invoke-permission";

    [ViewContext] [HtmlAttributeNotBound] public ViewContext ViewContextData { get; set; }

    /// <summary>
    /// permission unique names; separate several with a pipe "|" and any one of them is enough
    /// </summary>
    [HtmlAttributeName(AttributeName)]
    public string PermissionName { get; set; }

    // runs after the link and ajax tag helpers, so none of them can fill a suppressed element again
    public override int Order => int.MaxValue;

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var user = ViewContextData.HttpContext.User;
        var permissions = (PermissionName ?? string.Empty)
            .Split('|', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        if (user.Identity?.IsAuthenticated != true ||
            !await permissionService.CheckUserPermissionAsync(user.GetUserId(), permissions))
            output.SuppressOutput();
    }
}
