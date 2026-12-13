using TalkifySite.Domain.ViewModels.Order;

namespace TalkifySite.Application.Services.Interfaces;

public interface ISubscriptionService
{
    Task<SubscriptionOverviewViewModel> GetOverviewAsync(int userId);
    /// <summary>Plan items the user subscribes to right now (webinar passes are not subscriptions).</summary>
    Task<HashSet<int>> GetCurrentItemIdsAsync(int userId);
}
