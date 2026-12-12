using TalkifySite.Domain.Contracts;

namespace TalkifySite.Web.BackgroundServices;

/// <summary>Prepares the activity log once at start-up. Records older than the retention are dropped by MongoDB.</summary>
public sealed class UserActivityIndexes(IServiceScopeFactory scopes, ILogger<UserActivityIndexes> logger) : BackgroundService
{
    private static readonly TimeSpan KeepFor = TimeSpan.FromDays(180);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = scopes.CreateScope();
            await scope.ServiceProvider.GetRequiredService<IUserActivityRepository>().EnsureIndexesAsync(KeepFor);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "The activity log indexes were not created; is MongoDB running?");
        }
    }
}
