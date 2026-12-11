using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetAsync(int userId);
}
