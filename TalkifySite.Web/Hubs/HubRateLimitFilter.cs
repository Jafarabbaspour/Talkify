using System.Threading.RateLimiting;
using Microsoft.AspNetCore.SignalR;

namespace TalkifySite.Web.Hubs;

/// <summary>
/// Limits how often one connection may call hub methods. Connecting itself is an http request and falls under
/// the global request limit.
/// </summary>
public sealed class HubRateLimitFilter : IHubFilter
{
    private const int CallsPerWindow = 60;
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(10);
    private static readonly object Key = new();

    public ValueTask<object?> InvokeMethodAsync(HubInvocationContext invocationContext,
        Func<HubInvocationContext, ValueTask<object?>> next)
    {
        var items = invocationContext.Context.Items;
        FixedWindowRateLimiter limiter;
        lock (items)
        {
            if (items.TryGetValue(Key, out var existing))
                limiter = (FixedWindowRateLimiter)existing!;
            else
                items[Key] = limiter = new FixedWindowRateLimiter(
                    new FixedWindowRateLimiterOptions { PermitLimit = CallsPerWindow, Window = Window });
        }

        using var lease = limiter.AttemptAcquire();
        if (!lease.IsAcquired)
            throw new HubException("Too many requests.");

        return next(invocationContext);
    }

    public async Task OnDisconnectedAsync(HubLifetimeContext context, Exception? exception,
        Func<HubLifetimeContext, Exception?, Task> next)
    {
        var items = context.Context.Items;
        lock (items)
        {
            if (items.Remove(Key, out var limiter))
                ((FixedWindowRateLimiter)limiter!).Dispose();
        }

        await next(context, exception);
    }
}
