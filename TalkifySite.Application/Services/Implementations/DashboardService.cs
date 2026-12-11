using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Implementations;

public class DashboardService(
    IMeetingRepository meetings,
    IMeetingRecordingRepository recordings,
    IMeetingService meetingService,
    INotificationService notifications,
    IRoomService rooms) : IDashboardService
{
    public async Task<DashboardViewModel> GetAsync(int userId)
    {
        var now = DateTime.Now;
        var thisMonth = new DateTime(now.Year, now.Month, 1);
        var lastMonth = thisMonth.AddMonths(-1);
        var mine = await meetings.GetAllAsync(x => x.HostUserId == userId && !x.IsDeleted, default, "Participants");

        var endedThis = mine.Where(m => m.Status == MeetingStatus.Ended && (m.EndedAt ?? m.StartAt) >= thisMonth).ToList();
        var upcoming = mine.Where(m => m.Status is MeetingStatus.Scheduled or MeetingStatus.Live && m.StartAt >= now.AddHours(-6)).OrderBy(m => m.StartAt).ToList();

        // Persian week starts on Saturday; DayOfWeek.Saturday = 6.
        var saturday = now.Date.AddDays(-(((int)now.DayOfWeek + 1) % 7));
        var week = new int[7];
        foreach (var m in mine.Where(m => m.Status != MeetingStatus.Canceled && m.StartAt.Date >= saturday && m.StartAt.Date < saturday.AddDays(7)))
            week[(m_StartIndex(m.StartAt, saturday))]++;

        var limits = await meetingService.GetLimitsAsync(userId);
        var recs = await recordings.GetAllAsync(x => x.OwnerUserId == userId);
        var (_, activity) = await notifications.GetBellAsync(userId);
        var allRooms = await rooms.ListAsync(userId);

        MeetingListItemViewModel Item(Domain.Models.Meeting.Meeting m) => new()
        {
            Id = m.Id, Code = m.Code, Title = m.Title, Type = m.Type, Status = m.Status, StartAt = m.StartAt, DurationMinutes = m.DurationMinutes,
            ParticipantCount = m.Participants.Count(p => p.Status != ParticipantStatus.Denied)
        };

        return new DashboardViewModel
        {
            TotalMeetings = mine.Count(m => m.Status != MeetingStatus.Canceled),
            EndedThisMonth = endedThis.Count,
            EndedLastMonth = mine.Count(m => m.Status == MeetingStatus.Ended && (m.EndedAt ?? m.StartAt) >= lastMonth && (m.EndedAt ?? m.StartAt) < thisMonth),
            UpcomingCount = upcoming.Count,
            NextAt = upcoming.FirstOrDefault()?.StartAt,
            TalkMinutesThisMonth = (int)endedThis.Where(m => m.StartedAt != null && m.EndedAt != null).Sum(m => (m.EndedAt!.Value - m.StartedAt!.Value).TotalMinutes),
            ParticipantsThisMonth = endedThis.Sum(m => m.Participants.Count(p => !p.IsHost && p.Status != ParticipantStatus.Denied)),
            StorageUsedBytes = recs.Sum(r => r.SizeBytes),
            StorageQuotaMb = limits.StorageMb,
            Upcoming = upcoming.Take(3).Select(Item).ToList(),
            Recent = mine.Where(m => m.Status == MeetingStatus.Ended).OrderByDescending(m => m.EndedAt ?? m.StartAt).Take(3).Select(Item).ToList(),
            WeekCounts = week,
            Activity = activity,
            Rooms = allRooms.OrderByDescending(r => r.IsOpen).ThenByDescending(r => r.LastActivity).Take(3).ToList()
        };

        static int m_StartIndex(DateTime at, DateTime sat) => (int)(at.Date - sat).TotalDays;
    }
}
