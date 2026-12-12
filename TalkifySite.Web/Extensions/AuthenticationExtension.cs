using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.WebUtilities;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;

namespace TalkifySite.Web.Extensions;

public static class AuthenticationExtension
{
    public static IServiceCollection AddApplicationAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(option =>
        {
            option.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            option.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            option.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            option.DefaultSignOutScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        }).AddCookie(options =>
        {
            options.LoginPath = "/login";
            options.LogoutPath = "/logout";
            options.ExpireTimeSpan = TimeSpan.FromDays(30);
            options.AccessDeniedPath = "/account/access-denied";

            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            // Lax, not Strict: coming back from a bank must keep the user signed in
            options.Cookie.SameSite = SameSiteMode.Lax;

            // a deleted or deactivated account, or a changed password or mobile, ends the session now,
            // not when the cookie expires
            // a form posted after the session ended: come back to the page that held the form, not to the
            // POST address, which would answer a GET with "not found"
            var redirectToLogin = options.Events.OnRedirectToLogin;
            options.Events.OnRedirectToLogin = context =>
            {
                var request = context.Request;
                if (!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method))
                {
                    var login = $"{request.Scheme}://{request.Host}{request.PathBase}{options.LoginPath}";
                    context.RedirectUri =
                        Uri.TryCreate(request.Headers.Referer, UriKind.Absolute, out var page) &&
                        string.Equals(page.Authority, request.Host.Value, StringComparison.OrdinalIgnoreCase)
                            ? QueryHelpers.AddQueryString(login, options.ReturnUrlParameter, page.PathAndQuery)
                            : login;
                }

                return redirectToLogin(context);
            };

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