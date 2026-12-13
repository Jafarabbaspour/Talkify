using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class FormMessageTests(AppFixture app)
{
    [Fact]
    public async Task Forms_carry_only_persian_error_messages_and_load_the_validation_script()
    {
        var user = await app.CreateUserAsync();
        var client = new TestClient(app);
        var pages = new List<string>();
        foreach (var url in new[] { "/login", "/contact" })
            pages.Add(await client.Http.GetStringAsync(url));

        await client.LoginAsync(user.Mobile);
        foreach (var url in new[]
                 {
                     "/Userpanel/Meetings/New", "/Userpanel/Contacts/Edit", "/Userpanel/Rooms/Edit",
                     "/Userpanel/Webinars/New", "/Userpanel/Settings", "/Userpanel/Profile", "/Userpanel/Password",
                     "/Userpanel/Wallet", "/Userpanel/Tickets/New"
                 })
        {
            var response = await client.Http.GetAsync(url);
            if (response.StatusCode == HttpStatusCode.NotFound) continue;
            pages.Add(await response.Content.ReadAsStringAsync());
        }

        // the guest's waiting room has its own layout, and it needs the script too
        using var scope = app.Services.CreateScope();
        var created = await scope.ServiceProvider.GetRequiredService<IMeetingService>().CreateAsync(user.Id,
            new CreateMeetingViewModel { Title = "m", Type = MeetingType.Instant, MaxParticipants = 2, DurationMinutes = 30 });
        Assert.True(created.IsSuccess, created.Message);
        var guest = new TestClient(app);
        pages.Add(await guest.Http.GetStringAsync($"/m/{created.Value}"));

        Assert.All(pages, page => Assert.Contains("/talkify/js/forms.js", page));

        // the message attributes are the ones without a parameter suffix: data-val-required, not data-val-range-max
        var messages = pages
            .SelectMany(page => Regex.Matches(page, "data-val-[a-z]+=\"([^\"]*)\""))
            .Select(match => WebUtility.HtmlDecode(match.Groups[1].Value))
            .ToList();
        Assert.NotEmpty(messages);
        Assert.All(messages, message => Assert.DoesNotMatch("[A-Za-z]{3,}", message));
    }
}
