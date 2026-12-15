using System.Net;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class MeetingAppTests(AppFixture app)
{
    [Theory]
    [InlineData("/m/abc")]
    [InlineData("/m/abc/room")]
    [InlineData("/r/abc")]
    [InlineData("/w/abc?x=1")]
    public async Task The_site_forwards_meeting_addresses_to_the_app(string path)
    {
        var response = await new TestClient(app).Http.GetAsync(path);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("https://localhost:7155" + path, response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task A_host_signed_in_on_the_site_is_the_host_on_the_app()
    {
        var user = await app.CreateUserAsync();
        using var scope = app.Services.CreateScope();
        var created = await scope.ServiceProvider.GetRequiredService<IMeetingService>().CreateAsync(user.Id,
            new CreateMeetingViewModel { Title = "m", Type = MeetingType.Instant, MaxParticipants = 2, DurationMinutes = 30 });
        Assert.True(created.IsSuccess, created.Message);
        var waiting = $"/m/{created.Value}/waiting";

        var browser = new TestClient(app);
        var meetingApp = browser.OnMeetingApp($"/m/{created.Value}");
        Assert.Equal(HttpStatusCode.Unauthorized, (await meetingApp.Http.GetAsync(waiting)).StatusCode);

        await browser.LoginAsync(user.Mobile);
        Assert.Equal(HttpStatusCode.OK, (await meetingApp.Http.GetAsync(waiting)).StatusCode);
    }
}
