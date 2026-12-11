using TalkifySite.Domain.ViewModels.Order;

namespace TalkifySite.Application.Services.Interfaces;

public interface ISubscriptionService
{
    Task<SubscriptionOverviewViewModel> GetOverviewAsync(int userId);
    Task<List<PlanOfferViewModel>> GetPlansAsync(int userId);
}
