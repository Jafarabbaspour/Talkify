namespace TalkifySite.App.Extensions;

internal static class SecurityHeaders
{
    /// <summary>Meeting addresses are private: nothing here is indexed.</summary>
    internal static void UseSecurityHeaders(this WebApplication app) => app.Use((context, next) =>
    {
        var headers = context.Response.Headers;
        headers.XContentTypeOptions = "nosniff";
        headers.XFrameOptions = "SAMEORIGIN";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = "camera=(self), microphone=(self), display-capture=(self), usb=(), geolocation=()";
        headers.ContentSecurityPolicy = "frame-ancestors 'self'; base-uri 'self'; object-src 'none'";
        headers["X-Robots-Tag"] = "noindex, nofollow";
        return next(context);
    });
}
