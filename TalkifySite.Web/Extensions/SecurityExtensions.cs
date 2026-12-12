using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;

namespace TalkifySite.Web.Extensions;

/// <summary>One rate limit: how many requests a client may send in one fixed window.</summary>
public sealed class RateLimitRule
{
    public int PermitLimit { get; set; }
    public int WindowSeconds { get; set; }
}

/// <summary>Request limits and the trusted reverse proxy, both read from configuration.</summary>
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
    internal const string ContactForm = "contact-form";
    internal const string PasswordChange = "password-change";
    internal const string Upload = "upload";
    internal const string Ticket = "ticket";
    internal const string Message = "message";
    internal const string MeetingToken = "meeting-token";
    internal const string Feedback = "feedback";
    internal const string JobApplication = "job-application";

    /// <summary>
    /// Defaults of every policy. "RateLimiting:{name}:PermitLimit" and ":WindowSeconds" override them.
    /// Counters live in memory, so every application instance counts on its own.
    /// </summary>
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
        [SupportChat] = (30, 60),
        [ContactForm] = (5, 600),
        [PasswordChange] = (10, 600),
        [Upload] = (30, 600),
        [Ticket] = (20, 600),
        [Message] = (60, 60),
        // asked for again when a meeting reconnects
        [MeetingToken] = (60, 600),
        [Feedback] = (20, 600),
        [JobApplication] = (5, 600)
    };

    /// <summary>Ceiling for one client over all dynamic requests. Wide, because mobile operators share addresses.</summary>
    private const string GlobalPolicy = "Global";

    private static readonly (int Permits, int Seconds) GlobalDefault = (600, 60);

    #region Rate limiting

    internal static IServiceCollection AddApplicationRateLimiting(this IServiceCollection services,
        IConfiguration configuration)
    {
        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (context, cancellationToken) =>
            {
                var http = context.HttpContext;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    http.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);

                http.RequestServices.GetRequiredService<ILoggerFactory>()
                    .CreateLogger("TalkifySite.Security")
                    .LogWarning("SecurityEvent {SecurityEvent}: {Method} {Path} by {Client}",
                        "RateLimitRejected", http.Request.Method, http.Request.Path.Value, ClientKey(http));

                http.Response.ContentType = "text/plain; charset=utf-8";
                await http.Response.WriteAsync(
                    "تعداد درخواست‌ها زیاد است. چند دقیقه دیگر دوباره تلاش کنید.", cancellationToken);
            };

            var global = Rule(configuration, GlobalPolicy, GlobalDefault);
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(ClientKey(context), _ => global));

            foreach (var (name, fallback) in Policies)
            {
                var rule = Rule(configuration, name, fallback);
                options.AddPolicy(name, context =>
                    RateLimitPartition.GetFixedWindowLimiter(ClientKey(context), _ => rule));
            }
        });
    }

    private static FixedWindowRateLimiterOptions Rule(IConfiguration configuration, string name,
        (int Permits, int Seconds) fallback)
    {
        var configured = configuration.GetSection($"RateLimiting:{name}").Get<RateLimitRule>();
        return new FixedWindowRateLimiterOptions
        {
            PermitLimit = configured is { PermitLimit: > 0 } ? configured.PermitLimit : fallback.Permits,
            Window = TimeSpan.FromSeconds(configured is { WindowSeconds: > 0 }
                ? configured.WindowSeconds
                : fallback.Seconds)
        };
    }

    /// <summary>
    /// The signed-in user, or the caller's address. An ipv6 caller owns a whole /64, so that is one client.
    /// The address is only what the connection (or a trusted proxy) says, never a header read here.
    /// </summary>
    internal static string ClientKey(HttpContext context)
    {
        var userId = context.User.Identity?.IsAuthenticated == true
            ? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            : null;
        if (!string.IsNullOrEmpty(userId))
            return "user:" + userId;

        var address = context.Connection.RemoteIpAddress;
        if (address is null)
            return "ip:unknown";

        if (address.IsIPv4MappedToIPv6)
            address = address.MapToIPv4();

        if (address.AddressFamily != AddressFamily.InterNetworkV6)
            return "ip:" + address;

        var bytes = address.GetAddressBytes();
        Array.Clear(bytes, 8, 8);
        return "ip:" + new IPAddress(bytes) + "/64";
    }

    #endregion

    #region Reverse proxy

    /// <summary>
    /// Takes the visitor's address and scheme from a proxy, only for connections that come from a network listed in
    /// "ReverseProxy:KnownNetworks" (CIDR). With an empty list only the framework's loopback default applies.
    /// Behind Cloudflare set "ReverseProxy:ClientIpHeader" to "CF-Connecting-IP".
    /// </summary>
    internal static IServiceCollection AddApplicationForwardedHeaders(this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection("ReverseProxy");
        var networks = section.GetSection("KnownNetworks").Get<string[]>() ?? [];

        return services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

            var clientIpHeader = section["ClientIpHeader"];
            if (!string.IsNullOrWhiteSpace(clientIpHeader))
                options.ForwardedForHeaderName = clientIpHeader;

            // a wrong entry must stop the start: skipping it would put every visitor behind one rate limit
            foreach (var network in networks)
            {
                var parsed = System.Net.IPNetwork.Parse(network);
                options.KnownNetworks.Add(new Microsoft.AspNetCore.HttpOverrides.IPNetwork(parsed.BaseAddress,
                    parsed.PrefixLength));
            }
        });
    }

    #endregion
}
