using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class CaptchaTests(AppFixture app) : IAsyncLifetime
{
    public Task InitializeAsync() => app.UseCaptchaAsync(CaptchaType.MathCaptcha);

    public Task DisposeAsync() => app.UseCaptchaAsync(CaptchaType.None);

    /// <summary>Reads the first question on a page and works it out, as a visitor would.</summary>
    private static async Task<(string Id, string Answer)> SolveAsync(TestClient client, string page)
    {
        var html = WebUtility.HtmlDecode(await client.Http.GetStringAsync(page));
        var id = Regex.Match(html, "name=\"CaptchaChallengeId\" value=\"([0-9a-f]+)\"");
        var sum = Regex.Match(html, @"captcha-question[^>]*>\s*(\d+) ([+-]) (\d+) = \?");
        Assert.True(id.Success && sum.Success, $"No math captcha on {page}");

        int a = int.Parse(sum.Groups[1].Value), b = int.Parse(sum.Groups[3].Value);
        return (id.Groups[1].Value, (sum.Groups[2].Value == "+" ? a + b : a - b).ToString());
    }

    private static Task<HttpResponseMessage> LoginAsync(TestClient client, string mobile, string id, string answer) =>
        client.PostAsync("/login", ("PhoneNumber", mobile), ("Password", TestData.Password), ("UsePassword", "true"),
            ("CaptchaChallengeId", id), ("CaptchaToken", answer));

    [Fact]
    public async Task Login_needs_the_right_answer()
    {
        var mobile = (await app.CreateUserAsync()).Mobile;
        var client = new TestClient(app);

        var (id, _) = await SolveAsync(client, "/login");
        Assert.Equal(HttpStatusCode.OK, (await LoginAsync(client, mobile, id, "999")).StatusCode);

        (id, var answer) = await SolveAsync(client, "/login");
        Assert.Equal(HttpStatusCode.Redirect, (await LoginAsync(client, mobile, id, answer)).StatusCode);
    }

    [Theory]
    [InlineData('۰')] // Persian keyboard
    [InlineData('٠')] // Arabic keyboard
    public async Task An_answer_typed_with_local_digits_passes(char zero)
    {
        var mobile = (await app.CreateUserAsync()).Mobile;
        var client = new TestClient(app);
        var (id, answer) = await SolveAsync(client, "/login");
        var local = string.Concat(answer.Select(c => (char)(zero + (c - '0'))));

        Assert.Equal(HttpStatusCode.Redirect, (await LoginAsync(client, mobile, id, local)).StatusCode);
    }

    [Fact]
    public async Task One_answer_works_once_even_when_sent_ten_times_at_once()
    {
        var client = new TestClient(app);
        var (id, answer) = await SolveAsync(client, "/contact");
        var subject = "parallel " + Guid.NewGuid();
        var token = await client.TokenAsync();

        await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => client.Http.PostAsync("/Home/ContactUsForm",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Subject"] = subject, ["FullName"] = "A B", ["PhoneNumber"] = "09121234567", ["Message"] = "hello",
                ["CaptchaChallengeId"] = id, ["CaptchaToken"] = answer, ["__RequestVerificationToken"] = token
            }))));

        Assert.Equal(1, await app.DbAsync(db => db.ContactForms.CountAsync(x => x.Subject == subject)));
    }

    [Fact]
    public async Task No_protected_form_does_anything_without_an_answer()
    {
        var guest = new TestClient(app);
        var mobile = TestData.NewMobile();
        var sent = app.Sms.Sent.Count;

        await guest.PostAsync("/register", ("PhoneNumber", mobile));
        await guest.PostAsync("/login", ("PhoneNumber", mobile), ("UsePassword", "false"));
        Assert.False(await app.UserExistsAsync(mobile));
        Assert.Equal(sent, app.Sms.Sent.Count);

        var subject = "no captcha " + Guid.NewGuid();
        await guest.PostAsync("/Home/ContactUsForm", ("Subject", subject), ("FullName", "A B"),
            ("PhoneNumber", "09121234567"), ("Message", "hello"));
        Assert.False(await app.DbAsync(db => db.ContactForms.AnyAsync(x => x.Subject == subject)));

        var user = await app.CreateUserAsync(roleId: 1);
        var signedIn = new TestClient(app);
        var (id, answer) = await SolveAsync(signedIn, "/login");
        await LoginAsync(signedIn, user.Mobile, id, answer);
        await signedIn.PostAsync("/Userpanel/Tickets/New", ("Title", "no captcha"), ("PriorityId", "3"),
            ("Message.Message", "a problem long enough"));
        Assert.False(await app.DbAsync(db => db.Tickets.AnyAsync(x => x.UserId == user.Id)));

        string code;
        using (var scope = app.Services.CreateScope())
        {
            var created = await scope.ServiceProvider.GetRequiredService<IWebinarService>().CreateAsync(user.Id,
                new WebinarFormViewModel
                {
                    Title = "w", Speaker = "s", Date = DateTime.Today.AddDays(2), Time = TimeSpan.FromHours(10),
                    Capacity = 10, DurationMinutes = 30
                });
            Assert.True(created.IsSuccess, created.Message);
            code = created.Value;
        }

        var visitor = guest.OnMeetingApp($"/w/{code}");
        await visitor.PostAsync($"/w/{code}/register", ("Name", "A B"), ("Mobile", "09121234567"));
        Assert.Equal(0, await app.DbAsync(db => db.WebinarRegistrations.CountAsync(x => x.Webinar.Meeting.Code == code)));

        var (webinarId, webinarAnswer) = await SolveAsync(visitor, $"/w/{code}");
        await visitor.PostAsync($"/w/{code}/register", ("Name", "A B"), ("Mobile", "09121234567"),
            ("CaptchaChallengeId", webinarId), ("CaptchaToken", webinarAnswer));
        Assert.Equal(1, await app.DbAsync(db => db.WebinarRegistrations.CountAsync(x => x.Webinar.Meeting.Code == code)));
    }

    [Fact]
    public async Task A_new_question_can_be_asked_for_and_an_unknown_form_cannot()
    {
        var client = new TestClient(app);

        Assert.Contains("CaptchaChallengeId", await client.Http.GetStringAsync("/captcha/refresh/Login"));
        Assert.Equal(HttpStatusCode.NotFound, (await client.Http.GetAsync("/captcha/refresh/Nothing")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.Http.GetAsync("/captcha/refresh/99")).StatusCode);
    }

    [Fact]
    public async Task A_provider_without_keys_cannot_be_switched_on()
    {
        var admin = new TestClient(app);
        var user = await app.CreateUserAsync(roleId: 1);
        var (id, answer) = await SolveAsync(admin, "/login");
        await LoginAsync(admin, user.Mobile, id, answer);

        await admin.PostAsync("/Admin/Captcha/Settings", ("CaptchaSettings[0].CaptchaSection", "Login"),
            ("CaptchaSettings[0].CaptchaType", "GoogleRecaptchaV2"));
        await admin.PostAsync("/Admin/Captcha/Update", ("Id", "1"), ("CaptchaType", "ARCaptcha"),
            ("Title", "ar"), ("IsActive", "true"));

        Assert.False(await app.DbAsync(db => db.CaptchaSettings.AnyAsync(x => x.CaptchaType == CaptchaType.GoogleRecaptchaV2)));
        Assert.False(await app.DbAsync(db => db.Captchas.AnyAsync(x => x.IsActive)));

        // and with math captcha the same page saves
        await admin.PostAsync("/Admin/Captcha/Settings", ("CaptchaSettings[0].CaptchaSection", "Login"),
            ("CaptchaSettings[0].CaptchaType", "ImageCaptcha"));
        Assert.True(await app.DbAsync(db => db.CaptchaSettings.AnyAsync(
            x => x.CaptchaSection == CaptchaSection.Login && x.CaptchaType == CaptchaType.ImageCaptcha)));
        Assert.Contains("data:image/svg+xml;base64,",
            WebUtility.HtmlDecode(await new TestClient(app).Http.GetStringAsync("/login")));
    }
}
