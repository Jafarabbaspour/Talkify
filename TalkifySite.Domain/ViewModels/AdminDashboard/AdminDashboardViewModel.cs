using TalkifySite.Domain.ViewModels.Finance;

namespace TalkifySite.Domain.ViewModels.AdminDashboard;

public record DayCount(DateTime Day, int Count);
public record PlanRow(string Title, int Orders, decimal Revenue);
public record ActivityRow(string Type, string Title, DateTime Date, string? Url);

/// <summary>Raw counts of the platform for one period; the service turns them into the page.</summary>
public record PlatformCounts(
    int Users, int NewUsers, int NewUsersToday, int ActiveUsers,
    int Meetings, int MeetingsInPeriod, int LiveNow, int Participants,
    int Webinars, int WebinarRegistrations, int Recordings, long RecordingBytes,
    int PaidSubscribers, int OpenTickets, int UnansweredContactMessages, int PendingPayments);

public class AdminDashboardViewModel
{
    public AdminDashboardFilterViewModel Filter { get; set; } = new();
    public string? Error { get; set; }
    public string PeriodTitle { get; set; } = "";

    public required PlatformCounts Counts { get; set; }

    public decimal TodayRevenue { get; set; }
    public decimal PeriodRevenue { get; set; }
    public int PeriodOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public decimal WalletBalance { get; set; }

    public List<PlanRow> PopularPlans { get; set; } = [];
    public List<PlanRow> ActiveSubscriptions { get; set; } = [];
    public List<ActivityRow> Activities { get; set; } = [];

    /// <summary>chart data by html element id</summary>
    public Dictionary<string, ChartData> Charts { get; set; } = [];
}
