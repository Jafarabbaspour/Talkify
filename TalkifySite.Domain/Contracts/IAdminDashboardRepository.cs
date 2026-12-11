using TalkifySite.Domain.ViewModels.AdminDashboard;

namespace TalkifySite.Domain.Contracts;

/// <summary>Read only counts for the admin home page. One DbContext, so callers await these one by one.</summary>
public interface IAdminDashboardRepository
{
    Task<PlatformCounts> GetCountsAsync(DateTime from, DateTime to, DateTime today, DateTime now, CancellationToken ct = default);
    Task<List<DayCount>> GetNewUsersPerDayAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<List<DayCount>> GetMeetingsPerDayAsync(DateTime from, DateTime to, CancellationToken ct = default);

    /// <summary>People on a paid plan right now, per plan, with what each plan earned in the period.</summary>
    Task<List<PlanRow>> GetActiveSubscriptionsAsync(DateTime now, CancellationToken ct = default);

    Task<List<ActivityRow>> GetRecentActivitiesAsync(int take, CancellationToken ct = default);
}
