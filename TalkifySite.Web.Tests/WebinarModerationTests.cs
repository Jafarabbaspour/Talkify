using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class WebinarModerationTests(AppFixture app)
{
    private async Task<T> MeetingsAsync<T>(Func<IMeetingService, Task<T>> action)
    {
        using var scope = app.Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<IMeetingService>());
    }

    private static JsonElement Grant(string token)
    {
        var part = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
        var json = Encoding.UTF8.GetString(Convert.FromBase64String(part.PadRight(part.Length + (4 - part.Length % 4) % 4, '=')));
        return JsonDocument.Parse(json).RootElement.GetProperty("video");
    }

    [Fact]
    public async Task A_webinar_attendee_speaks_or_is_silenced_only_as_the_host_says()
    {
        var host = await app.CreateUserAsync();
        var other = await app.CreateUserAsync();
        var (meeting, guest) = await app.DbAsync(async db =>
        {
            var m = new Meeting
            {
                Code = Guid.NewGuid().ToString("N")[..12], Title = "w", HostUserId = host.Id, Type = MeetingType.Webinar,
                Status = MeetingStatus.Live, StartAt = DateTime.Now, DurationMinutes = 30, MaxParticipants = 10,
                AllowChat = true, AllowMic = true, AllowCamera = true, CreatedDate = DateTime.Now
            };
            var p = new MeetingParticipant { Meeting = m, DisplayName = "g", Key = Guid.NewGuid(), Status = ParticipantStatus.Admitted, CreatedDate = DateTime.Now };
            db.Add(p);
            await db.SaveChangesAsync();
            return (m, p);
        });
        // a fresh token is what a reload gets: the host's choice has to be in it
        async Task<(bool Publish, bool Chat)> Token()
        {
            var access = await MeetingsAsync(s => s.GetRoomAccessAsync(meeting.Code, guest.Key));
            var grant = Grant(access.Value.Token);
            return (grant.GetProperty("canPublish").GetBoolean(), grant.GetProperty("canPublishData").GetBoolean());
        }

        Assert.Equal((false, true), await Token());

        await MeetingsAsync(s => s.SetChatAsync(meeting.Code, host.Id, guest.Id, true));
        await MeetingsAsync(s => s.SetSpeakAsync(meeting.Code, host.Id, guest.Id, true));
        Assert.Equal((true, false), await Token());

        await MeetingsAsync(s => s.SetChatAsync(meeting.Code, host.Id, guest.Id, false));
        await MeetingsAsync(s => s.SetChatAsync(meeting.Code, host.Id, null, true));
        Assert.Equal((true, false), await Token());

        var intruder = await MeetingsAsync(s => s.SetChatAsync(meeting.Code, other.Id, null, false));
        Assert.True(intruder.IsFailure);
        var client = new TestClient(app);
        await client.LoginAsync(other.Mobile);
        // the post needs a token of this user: the lobby of their own meeting has one
        var own = await MeetingsAsync(s => s.CreateAsync(other.Id, new CreateMeetingViewModel
            { Title = "o", Type = MeetingType.Instant, MaxParticipants = 2, DurationMinutes = 30 }));
        var answer = await client.OnMeetingApp($"/m/{own.Value}").PostAsync($"/m/{meeting.Code}/speak", ("id", guest.Id.ToString()), ("allow", "false"));
        Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
        Assert.Equal((true, false), await Token());
    }
}
