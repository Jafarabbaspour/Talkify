using System.Security.Claims;
using System.Threading.RateLimiting;

namespace TalkifySite.Web.Extensions;

/// <summary>Request limits. Counters live in memory, so every application instance counts on its own.</summary>
internal static class SecurityExtensions
{
    internal const string Login = "login";
    internal const string Register = "register";
    internal const string OtpVerify = "otp-verify";
    internal const string OtpSend = "otp-send";
    internal const string Subscribe = "subscribe";
    internal const string MeetingJoin = "meeting-join";
    internal const string Payment = "payment";
    internal const string SupportChat = "support-chat";

    private static readonly Dictionary<string, (int Permits, int Seconds)> Policies = new()
    {
        [Login] = (10, 600),
        [Register] = (10, 600),
        [OtpVerify] = (15, 600),
        // every request here sends a paid SMS
        [OtpSend] = (5, 600),
        [Subscribe] = (5, 600),
        // the meeting password can be tried here
        [MeetingJoin] = (20, 600),
        // opening a bank page: a few a minute is plenty for a person
        [Payment] = (20, 600),
        // guests can write, so one person cannot flood the admins
        [SupportChat] = (30, 60)
    };

    internal static IServiceCollection AddApplicationRateLimiting(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
                await context.HttpContext.Response.WriteAsync(
                    "تعداد درخواست‌ها زیاد است. چند دقیقه دیگر دوباره تلاش کنید.", cancellationToken);
            };

            foreach (var (name, (permits, seconds)) in Policies)
                options.AddPolicy(name, context => RateLimitPartition.GetFixedWindowLimiter(ClientKey(context),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permits, Window = TimeSpan.FromSeconds(seconds)
                    }));
        });

    /// <summary>The signed-in user, or the caller's address.</summary>
    internal static string ClientKey(HttpContext context) =>
        context.User.Identity?.IsAuthenticated == true
            ? "user:" + context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            : "ip:" + context.Connection.RemoteIpAddress;
}
