using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;

namespace TalkifySite.App.Extensions;

/// <summary>This host never signs anyone in. It reads the site's cookie, and sends visitors without one to the site.</summary>
internal static class AuthenticationExtension
{
    internal static IServiceCollection AddApplicationAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
        {
            options.ExpireTimeSpan = TimeSpan.FromDays(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
            if (configuration["SharedAuth:CookieDomain"] is { Length: > 0 } domain) options.Cookie.Domain = domain;

            // only host actions need sign-in, and the room calls them with fetch: a status, not a redirect
            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };

            // a deleted or deactivated account, or a changed password or mobile, ends the session now
            options.Events.OnValidatePrincipal = async context =>
            {
                var users = context.HttpContext.RequestServices.GetRequiredService<IUserService>();
                var principal = context.Principal;

                if (int.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) &&
                    await users.IsSessionValidAsync(userId, principal!.FindFirstValue(CustomClaimTypes.SessionStamp)))
                    return;

                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            };
        });
        services.AddAuthorization();
        return services;
    }
}
