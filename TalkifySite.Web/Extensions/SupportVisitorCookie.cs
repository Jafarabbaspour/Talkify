using System.Security.Cryptography;
using TalkifySite.Application.Extensions;
using TalkifySite.Domain.ViewModels.Support;
using Microsoft.AspNetCore.WebUtilities;

namespace TalkifySite.Web.Extensions;

/// <summary>
/// Identifies the user side of a support chat. Anonymous visitors get a random token in an HttpOnly
/// cookie; it is only ever issued by the server and never read from the request body.
/// </summary>
public static class SupportVisitorCookie
{
    private const string Name = "talkify_support";
    private const int TokenBytes = 32;

    public static SupportVisitor GetSupportVisitor(this HttpContext context)
    {
        int userId = context.User.Identity?.IsAuthenticated == true ? context.User.GetUserId() : 0;
        var token = context.Request.Cookies[Name];

        return new SupportVisitor(userId > 0 ? userId : null, string.IsNullOrEmpty(token) ? null : token);
    }

    /// <summary>The visitor, issuing the cookie first when an anonymous one has none.</summary>
    public static SupportVisitor EnsureSupportVisitor(this HttpContext context)
    {
        var visitor = context.GetSupportVisitor();
        if (visitor.UserId is not null || visitor.Token is not null)
            return visitor;

        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(TokenBytes));
        context.Response.Cookies.Append(Name, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = context.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            IsEssential = true,
            MaxAge = TimeSpan.FromDays(365)
        });

        return visitor with { Token = token };
    }
}
