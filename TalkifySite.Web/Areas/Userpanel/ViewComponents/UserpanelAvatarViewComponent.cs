using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;

namespace TalkifySite.Web.Areas.Userpanel.ViewComponents;

/// <summary>
/// The signed-in user's picture: their uploaded avatar, or the default face.
/// Usage: <c>@await Component.InvokeAsync("UserpanelAvatar", new { size = 40 })</c>
/// </summary>
public class UserpanelAvatarViewComponent(IUserService userService) : ViewComponent
{
    public const string DefaultAvatar = "/talkify/images/person-1.svg#face";

    public async Task<IViewComponentResult> InvokeAsync(int size = 40, string? cssClass = null)
    {
        var url = DefaultAvatar;
        if (int.TryParse(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            var user = await userService.GetByIdForUserPanelAsync(userId);
            if (user.IsSuccess && !string.IsNullOrWhiteSpace(user.Value.AvatarImageName))
                url = FilePaths.UserThumbAvatar + user.Value.AvatarImageName;
        }

        ViewData["Size"] = Math.Clamp(size, 16, 256);
        ViewData["CssClass"] = cssClass;
        return View("Default", url);
    }
}
