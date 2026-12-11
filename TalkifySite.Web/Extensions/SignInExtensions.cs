using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.ViewModels.Client.User;

namespace TalkifySite.Web.Extensions;

/// <summary>The one place that builds the sign-in cookie.</summary>
internal static class SignInExtensions
{
    internal static Task SignInUserAsync(this HttpContext context, AuthenticateUserViewModel user)
    {
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.FullName ?? string.Empty),
            new(ClaimTypes.MobilePhone, user.Mobile ?? string.Empty),
            new(CustomClaimTypes.SessionStamp, user.SessionStamp ?? string.Empty)
        ];

        return context.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties { IsPersistent = true });
    }
}
