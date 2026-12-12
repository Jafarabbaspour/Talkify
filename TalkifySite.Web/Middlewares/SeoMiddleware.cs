using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Middlewares;

/// <summary>
/// Redirects and renamed pages of the SEO module, security headers, and the noindex header of addresses
/// that must never show up in search results.
/// </summary>
public class SeoMiddleware(RequestDelegate next, ILogger<SeoMiddleware> logger)
{
    /// <summary>Panels, account pages, meeting links and ajax endpoints.</summary>
    private static readonly string[] NeverIndexed =
    [
        "/admin", "/userpanel", "/account", "/login", "/register", "/confirm-otp", "/captcha", "/payment",
        "/start-pay", "/support-chat", "/m", "/r", "/w"
    ];

    private static readonly string[] Private = ["/admin", "/userpanel", "/payment", "/start-pay"];

    public async Task InvokeAsync(HttpContext context, ISeoService seoService)
    {
        var path = context.Request.Path;
        var headers = context.Response.Headers;

        headers.XContentTypeOptions = "nosniff";
        headers.XFrameOptions = "SAMEORIGIN";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = "camera=(self), microphone=(self), display-capture=(self), usb=(), geolocation=()";
        // no script-src yet: the views still use inline scripts. no form-action: payment forms redirect to the banks
        headers.ContentSecurityPolicy = "frame-ancestors 'self'; base-uri 'self'; object-src 'none'";

        // panel and payment pages hold private data; they must not stay in a shared or back-button cache
        if (Private.Any(x => path.StartsWithSegments(x)))
            headers.CacheControl = "no-store";

        if (NeverIndexed.Any(x => path.StartsWithSegments(x)))
            headers["X-Robots-Tag"] = "noindex, nofollow";

        // an uploaded svg opened on its own must not run scripts on this site
        if (path.StartsWithSegments("/content") && path.Value!.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            headers.ContentSecurityPolicy = "default-src 'none'; style-src 'unsafe-inline'; sandbox";

        SeoRoute? route = null;
        try
        {
            route = await seoService.ResolveRouteAsync(path.Value ?? "/", context.Request.QueryString.Value ?? "",
                context.RequestAborted);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // a broken SEO setting must not take the site down
            logger.LogError(exception, "SEO routing failed for {Path}", path);
        }

        // only reads are redirected; a form post keeps its address and body
        var isRead = HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method);
        if (isRead && route?.RedirectUrl is { } url)
        {
            context.Response.StatusCode = route.StatusCode;
            context.Response.Headers.Location = context.Request.PathBase + url;
            // browsers keep a 301 for good unless told otherwise; a rule the admin changes back would then loop.
            // search engines still read it as permanent
            context.Response.Headers.CacheControl = "no-cache";
            return;
        }

        if (route?.RewritePath is { } real)
            context.Request.Path = real;

        await next(context);
    }
}
