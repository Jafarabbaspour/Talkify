using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Models.User;
using TalkifySite.Domain.Models.Role;

namespace TalkifySite.Web.Tests;

/// <summary>One visitor: own cookies, own address, redirects not followed.</summary>
public sealed partial class TestClient
{
    private static int _addresses;

    private readonly AppFixture _app;
    private readonly CookieContainer _cookies = new();
    private readonly string _address;
    private string _tokenPage = "/";

    public HttpClient Http { get; }

    public TestClient(AppFixture app, string? address = null)
    {
        _app = app;
        var number = Interlocked.Increment(ref _addresses);
        _address = address ?? $"10.{number / 250 % 250}.{number % 250}.1";
        Http = CreateHttp(app.CreateDefaultClient);
    }

    private TestClient(TestClient visitor, string tokenPage)
    {
        (_app, _address, _cookies, _tokenPage) = (visitor._app, visitor._address, visitor._cookies, tokenPage);
        Http = CreateHttp(_app.Meetings.CreateDefaultClient);
    }

    /// <summary>The same browser, now on the meeting app. Like a browser, it sends the site's cookies there too.</summary>
    public TestClient OnMeetingApp(string tokenPage) => new(this, tokenPage);

    private HttpClient CreateHttp(Func<Uri, DelegatingHandler[], HttpClient> create)
    {
        // https: the auth and antiforgery cookies are Secure
        var http = create(new Uri("https://localhost"), [new CookieContainerHandler(_cookies)]);
        http.DefaultRequestHeaders.Add(AppFixture.ClientIpHeader, _address);
        return http;
    }

    /// <summary>The token belongs to the signed-in user, so it is read again before every post.</summary>
    public async Task<string> TokenAsync(string? page = null)
    {
        page ??= _tokenPage;
        var response = await Http.GetAsync(page);
        var html = await response.Content.ReadAsStringAsync();
        var match = TokenPattern().Match(html);
        Assert.True(match.Success,
            $"No antiforgery token on {page} ({(int)response.StatusCode}). {_app.Exceptions.Describe()}");
        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }

    /// <summary>Posts a form like a browser does, with a valid antiforgery token.</summary>
    public async Task<HttpResponseMessage> PostAsync(string url, params (string Name, string? Value)[] fields)
    {
        var token = await TokenAsync();
        var values = fields.Select(f => new KeyValuePair<string, string>(f.Name, f.Value ?? ""))
            .Append(new("__RequestVerificationToken", token));
        return await Http.PostAsync(url, new FormUrlEncodedContent(values));
    }

    public async Task LoginAsync(string mobile, string password = TestData.Password)
    {
        var response = await PostAsync("/login",
            ("PhoneNumber", mobile), ("Password", password), ("UsePassword", "true"));
        Assert.True(response.StatusCode == HttpStatusCode.Redirect,
            $"Login of {mobile} answered {(int)response.StatusCode}. {_app.Exceptions.Describe()}");
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenPattern();
}

public static class TestData
{
    public const string Password = "Test-Pass-12345";

    private static int _mobiles;

    public static string NewMobile() => $"0990{Interlocked.Increment(ref _mobiles):D7}";

    /// <summary>A signed-up, active user; role 1 is the full admin.</summary>
    public static Task<User> CreateUserAsync(this AppFixture app, short? roleId = null) => app.DbAsync(async db =>
    {
        var user = new User
        {
            FirstName = "Test", LastName = "User", Mobile = NewMobile(), IsActive = true,
            Password = Password.HashPassword(), CreatedDate = DateTime.Now
        };
        db.Add(user);
        await db.SaveChangesAsync();

        if (roleId is { } role)
        {
            db.Add(new UserRoleMapping { UserId = user.Id, RoleId = role, CreatedDate = DateTime.Now });
            await db.SaveChangesAsync();
        }

        return user;
    });

    public static Task<bool> UserExistsAsync(this AppFixture app, string mobile) =>
        app.DbAsync(db => db.Set<User>().AnyAsync(u => u.Mobile == mobile));
}
