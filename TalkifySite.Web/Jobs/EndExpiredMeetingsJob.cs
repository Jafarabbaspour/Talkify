using Quartz;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.Jobs;

/// <summary>Every minute: close meetings that ran past the plan limit or were abandoned, and send 15-minute reminders.</summary>
[DisallowConcurrentExecution]
public class EndExpiredMeetingsJob(IMeetingService meetings) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        await meetings.EndExpiredAsync();
        await meetings.SendRemindersAsync();
    }
}
