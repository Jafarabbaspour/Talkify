using DeviceDetectorNET;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Controllers;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Models.UserActivities;
using TalkifySite.Infra.Data.Seeds;

namespace TalkifySite.Web.Middlewares;

/// <summary>
/// Records every request to an admin page: who, what, from where, with which form and how it ended.
/// It wraps authorization, so refused requests are recorded too. A failing log never fails the request.
/// </summary>
public sealed class UserActivityMiddleware(RequestDelegate next, ILogger<UserActivityMiddleware> logger)
{
    private const int MaxFields = 40;
    private const int MaxValueLength = 200;

    private static readonly string[] SecretParts = ["password", "secret", "key", "token", "captcha", "merchant", "terminal"];

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var action = endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();

        if (action is null || !context.Request.Path.StartsWithSegments("/admin") ||
            endpoint!.Metadata.GetMetadata<IgnoreUserActivityAttribute>() is not null)
        {
            await next(context);
            return;
        }

        var failed = true;
        try
        {
            await next(context);
            failed = false;
        }
        finally
        {
            await RecordAsync(context, endpoint, action, failed ? StatusCodes.Status500InternalServerError : context.Response.StatusCode);
        }
    }

    private async Task RecordAsync(HttpContext context, Endpoint endpoint, ControllerActionDescriptor action, int status)
    {
        try
        {
            var activity = new UserActivity
            {
                Description = Describe(endpoint, action),
                UserId = context.User.Identity?.IsAuthenticated == true ? Application.Extensions.IdentityExtensions.GetUserId(context.User) : null,
                Area = "Admin",
                Method = context.Request.Method,
                Url = Cut(context.Request.Path + context.Request.QueryString, 500),
                StatusCode = status,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                FormData = FormOf(context)
            };
            ReadDevice(activity, context.Request.Headers);

            await context.RequestServices.GetRequiredService<IUserActivityService>().InsertAsync(activity);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "The admin activity of {Path} was not recorded", context.Request.Path.Value);
        }
    }

    /// <summary>The Persian name of the permission the action asks for, the narrowest one first.</summary>
    private static string Describe(Endpoint endpoint, ControllerActionDescriptor action)
    {
        if (endpoint.Metadata.GetMetadata<UserActivityLogAttribute>() is { } named)
            return named.Description;

        var permission = endpoint.Metadata.GetOrderedMetadata<InvokePermissionAttribute>().LastOrDefault()?.PermissionName;
        var title = PermissionSeeds.Permissions.FirstOrDefault(x => x.UniqueName == permission)?.DisplayName;
        return $"{title ?? "پنل مدیریت"} ({action.ControllerName}/{action.ActionName})";
    }

    /// <summary>Only a form the request already parsed; secrets are left out and long values cut.</summary>
    private static string? FormOf(HttpContext context)
    {
        if (context.Features.Get<IFormFeature>()?.Form is not { } form) return null;

        var fields = form
            .Where(x => !SecretParts.Any(part => x.Key.Contains(part, StringComparison.OrdinalIgnoreCase)))
            .Take(MaxFields)
            .Select(x => $"{Cut(x.Key, 100)}={Cut(x.Value.ToString(), MaxValueLength)}")
            .Concat(form.Files.Select(x => $"{x.Name}=[{Cut(x.FileName, 100)}، {x.Length} بایت]"));
        return string.Join("\n", fields);
    }

    private static string Cut(string value, int length) => value.Length <= length ? value : value[..length] + "…";

    private static void ReadDevice(UserActivity activity, IHeaderDictionary headers)
    {
        var detector = new DeviceDetector(Cut(headers.UserAgent.ToString(), 500),
            ClientHints.Factory(headers.ToDictionary(x => x.Key, x => x.Value.FirstOrDefault())));
        detector.Parse();

        if (detector.IsBot())
        {
            var bot = detector.GetBot().Match;
            activity.IsBot = true;
            activity.BotName = bot?.Name;
            activity.BotCategory = bot?.Category;
            activity.BotProducer = bot?.Producer?.Name;
            activity.BotUrl = bot?.Url;
            return;
        }

        var client = detector.GetClient().Match;
        var os = detector.GetOs().Match;
        activity.BrowserName = client?.Name;
        activity.BrowserVersion = client?.Version;
        activity.Os = os?.Name;
        activity.OsVersion = os?.Version;
        activity.OsPlatform = os?.Platform;
        activity.Device = detector.GetDeviceName();
        activity.Brand = detector.GetBrandName();
        activity.Model = detector.GetModel();
    }
}
