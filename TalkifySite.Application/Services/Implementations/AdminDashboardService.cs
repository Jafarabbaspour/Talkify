using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Tools;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.ViewModels.AdminDashboard;
using TalkifySite.Domain.ViewModels.Finance;

namespace TalkifySite.Application.Services.Implementations;

public class AdminDashboardService(IAdminDashboardRepository dashboard, IFinancialReportRepository finance) : IAdminDashboardService
{
    private const int MaxChartDays = 90;

    public async Task<AdminDashboardViewModel> GetAsync(AdminDashboardFilterViewModel filter, CancellationToken ct = default)
    {
        filter ??= new();
        if (!Enum.IsDefined(filter.Period)) filter.Period = DashboardPeriod.Last30Days;

        var today = DashboardCalendar.Today;
        var range = DashboardCalendar.GetRange(filter, today);
        var invalid = range is null;
        // a bad custom range falls back to the default one so the page still opens
        var (from, to) = range ?? DashboardCalendar.GetRange(new AdminDashboardFilterViewModel(), today)!.Value;
        var now = DateTime.Now;

        var counts = await dashboard.GetCountsAsync(from, to, today, now, ct);
        var model = new AdminDashboardViewModel
        {
            Filter = filter,
            Counts = counts,
            Error = invalid ? "بازه واردشده معتبر نیست؛ حداکثر ۳۶۶ روز و تاریخ شروع پیش از پایان." : null,
            PeriodTitle = $"{from.ToShamsi()} تا {to.AddDays(-1).ToShamsi()}"
        };

        var period = await finance.GetSalesTotalsAsync(from, to, ct);
        var todaySales = await finance.GetSalesTotalsAsync(today, today.AddDays(1), ct);
        var all = await finance.GetSalesTotalsAsync(null, null, ct);
        model.PeriodRevenue = period.Net;
        model.PeriodOrders = period.Count;
        model.TodayRevenue = todaySales.Net;
        model.TotalRevenue = all.Net;
        model.TotalOrders = all.Count;
        model.WalletBalance = (await finance.GetWalletTotalsAsync(ct)).Balance;

        model.PopularPlans = (await finance.GetPlanSalesAsync(from, to, ct))
            .Select(x => new PlanRow($"{x.Plan}، {x.Length}", x.Totals.Count, x.Totals.Net)).Take(6).ToList();
        model.ActiveSubscriptions = await dashboard.GetActiveSubscriptionsAsync(now, ct);
        model.Activities = await dashboard.GetRecentActivitiesAsync(6, ct);

        // revenue per day, new users and meetings: the last MaxChartDays days of the period
        var chartFrom = to.AddDays(-MaxChartDays) > from ? to.AddDays(-MaxChartDays) : from;
        var days = DashboardCalendar.Days(chartFrom, to).ToList();
        var labels = days.Select(x => x.ToShamsi()).ToList();

        var sales = (await finance.GetDailySalesAsync(chartFrom, to, ct)).ToDictionary(x => x.Day, x => x.Net);
        var users = (await dashboard.GetNewUsersPerDayAsync(chartFrom, to, ct)).ToDictionary(x => x.Day, x => x.Count);
        var meetings = (await dashboard.GetMeetingsPerDayAsync(chartFrom, to, ct)).ToDictionary(x => x.Day, x => x.Count);

        model.Charts["revenue"] = new ChartData(labels, [new ChartSeries("درآمد خالص", days.Select(d => sales.GetValueOrDefault(d)).ToList())]);
        model.Charts["growth"] = new ChartData(labels,
        [
            new ChartSeries("کاربر جدید", days.Select(d => (decimal)users.GetValueOrDefault(d)).ToList()),
            new ChartSeries("جلسه ساخته‌شده", days.Select(d => (decimal)meetings.GetValueOrDefault(d)).ToList())
        ]);
        model.Charts["plans"] = new ChartData(model.ActiveSubscriptions.Select(x => x.Title).ToList(),
            [new ChartSeries("اشتراک فعال", model.ActiveSubscriptions.Select(x => (decimal)x.Orders).ToList())]);
        return model;
    }
}
