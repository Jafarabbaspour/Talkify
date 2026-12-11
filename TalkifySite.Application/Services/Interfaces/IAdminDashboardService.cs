using TalkifySite.Domain.ViewModels.AdminDashboard;

namespace TalkifySite.Application.Services.Interfaces;

public interface IAdminDashboardService
{
    Task<AdminDashboardViewModel> GetAsync(AdminDashboardFilterViewModel filter, CancellationToken ct = default);
}
