using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Enums.Ticket;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.ViewModels.AdminDashboard;

namespace TalkifySite.Data.Repositories;

public class AdminDashboardRepository(TalkifySiteDbContext context) : IAdminDashboardRepository
{
    public async Task<PlatformCounts> GetCountsAsync(DateTime from, DateTime to, DateTime today, DateTime now, CancellationToken ct = default)
    {
        var users = context.Users.AsNoTracking().Where(x => !x.IsDeleted);
        var meetings = context.Meetings.AsNoTracking().Where(x => !x.IsDeleted);
        var recordings = context.MeetingRecordings.AsNoTracking().Where(x => !x.IsDeleted);

        var userTotal = await users.CountAsync(ct);
        var newUsers = await users.CountAsync(x => x.CreatedDate >= from && x.CreatedDate < to, ct);
        var newToday = await users.CountAsync(x => x.CreatedDate >= today, ct);
        var activeUsers = await users.CountAsync(x => x.IsActive, ct);

        var meetingTotal = await meetings.CountAsync(ct);
        var inPeriod = await meetings.CountAsync(x => x.CreatedDate >= from && x.CreatedDate < to, ct);
        var live = await meetings.CountAsync(x => x.Status == MeetingStatus.Live, ct);
        var participants = await context.MeetingParticipants.AsNoTracking().CountAsync(x => !x.IsDeleted && x.CreatedDate >= from && x.CreatedDate < to, ct);

        var webinars = await context.Webinars.AsNoTracking().CountAsync(x => !x.IsDeleted, ct);
        var registrations = await context.WebinarRegistrations.AsNoTracking().CountAsync(x => !x.IsDeleted, ct);
        var recordingCount = await recordings.CountAsync(ct);
        var bytes = await recordings.SumAsync(x => (long?)x.SizeBytes, ct) ?? 0;

        var paid = await context.UserPlans.AsNoTracking()
            .Where(x => !x.IsDeleted && x.StartDate <= now && (x.EndDate == null || x.EndDate > now) && x.PlanItem.Price > 0
                        && x.PlanItem.Plan.Product != PlanProduct.Webinar)
            .Select(x => x.UserId).Distinct().CountAsync(ct);

        var openTickets = await context.Tickets.AsNoTracking().CountAsync(x => !x.IsDeleted && x.TicketStatus == TicketStatus.InProgress, ct);
        var unanswered = await context.ContactForms.AsNoTracking().CountAsync(x => !x.IsDeleted && x.Answer == null, ct);
        var pending = await context.PaymentRequests.AsNoTracking()
            .CountAsync(x => !x.IsDeleted && !x.Payed && x.WalletTransaction.Status == WalletTransactionStatus.Pending && x.WalletTransaction.ExpireTime > now, ct);

        return new PlatformCounts(userTotal, newUsers, newToday, activeUsers, meetingTotal, inPeriod, live, participants,
            webinars, registrations, recordingCount, bytes, paid, openTickets, unanswered, pending);
    }

    public async Task<List<DayCount>> GetNewUsersPerDayAsync(DateTime from, DateTime to, CancellationToken ct = default) =>
        (await context.Users.AsNoTracking().Where(x => !x.IsDeleted && x.CreatedDate >= from && x.CreatedDate < to)
            .GroupBy(x => x.CreatedDate.Date).Select(g => new { Day = g.Key, Count = g.Count() }).ToListAsync(ct))
        .Select(x => new DayCount(x.Day, x.Count)).ToList();

    public async Task<List<DayCount>> GetMeetingsPerDayAsync(DateTime from, DateTime to, CancellationToken ct = default) =>
        (await context.Meetings.AsNoTracking().Where(x => !x.IsDeleted && x.CreatedDate >= from && x.CreatedDate < to)
            .GroupBy(x => x.CreatedDate.Date).Select(g => new { Day = g.Key, Count = g.Count() }).ToListAsync(ct))
        .Select(x => new DayCount(x.Day, x.Count)).ToList();

    public async Task<List<PlanRow>> GetActiveSubscriptionsAsync(DateTime now, CancellationToken ct = default) =>
        (await context.UserPlans.AsNoTracking()
            .Where(x => !x.IsDeleted && x.StartDate <= now && (x.EndDate == null || x.EndDate > now)
                        && x.PlanItem.Plan.Product != PlanProduct.Webinar)
            .GroupBy(x => x.PlanItem.Plan.Title).Select(g => new { Title = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).ToListAsync(ct))
        .Select(x => new PlanRow(x.Title, x.Count, 0)).ToList();

    public async Task<List<ActivityRow>> GetRecentActivitiesAsync(int take, CancellationToken ct = default)
    {
        var users = await context.Users.AsNoTracking().Where(x => !x.IsDeleted).OrderByDescending(x => x.CreatedDate).Take(take)
            .Select(x => new { x.Id, x.FirstName, x.LastName, x.Mobile, x.CreatedDate }).ToListAsync(ct);
        var orders = await context.Orders.AsNoTracking().Where(x => !x.IsDeleted).OrderByDescending(x => x.CreatedDate).Take(take)
            .Select(x => new { x.Id, x.PlanTitle, x.LengthTitle, x.FinalAmount, x.CreatedDate, x.User.Mobile }).ToListAsync(ct);
        var meetings = await context.Meetings.AsNoTracking().Where(x => !x.IsDeleted).OrderByDescending(x => x.CreatedDate).Take(take)
            .Select(x => new { x.Title, x.CreatedDate, Host = x.HostUser.Mobile }).ToListAsync(ct);

        var rows = new List<(DateTime Date, ActivityRow Row)>();
        rows.AddRange(users.Select(x => (x.CreatedDate, new ActivityRow("کاربر جدید", string.IsNullOrWhiteSpace(x.FirstName + x.LastName) ? x.Mobile : $"{x.FirstName} {x.LastName}".Trim(), x.CreatedDate, $"/Admin/User/Detail/{x.Id}"))));
        rows.AddRange(orders.Select(x => (x.CreatedDate, new ActivityRow("سفارش", $"{x.PlanTitle}، {x.LengthTitle} — {x.FinalAmount:#,0} تومان ({x.Mobile})", x.CreatedDate, $"/Admin/Order/Detail/{x.Id}"))));
        rows.AddRange(meetings.Select(x => (x.CreatedDate, new ActivityRow("جلسه", $"{x.Title} ({x.Host})", x.CreatedDate, null))));
        return rows.OrderByDescending(x => x.Date).Take(take * 2).Select(x => x.Row).ToList();
    }
}
