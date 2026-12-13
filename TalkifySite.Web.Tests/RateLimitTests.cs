using System.Net;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class RateLimitTests(AppFixture app)
{
    /// <summary>A sign-in attempt that fails; the login policy allows ten in ten minutes.</summary>
    private static Task<HttpResponseMessage> TryLoginAsync(TestClient client, string? forwardedFor = null)
    {
        if (forwardedFor is not null)
        {
            client.Http.DefaultRequestHeaders.Remove("X-Forwarded-For");
            client.Http.DefaultRequestHeaders.Add("X-Forwarded-For", forwardedFor);
        }

        return client.PostAsync("/login", ("PhoneNumber", TestData.NewMobile()), ("Password", "wrong"),
            ("UsePassword", "true"));
    }

    private static async Task UseUpAsync(TestClient client, string? forwardedFor = null)
    {
        for (var i = 0; i < 10; i++)
            Assert.Equal(HttpStatusCode.OK, (await TryLoginAsync(client, forwardedFor)).StatusCode);
    }

    [Fact]
    public async Task The_eleventh_try_is_refused_and_says_when_to_come_back()
    {
        var client = new TestClient(app);
        await UseUpAsync(client);

        var refused = await TryLoginAsync(client);

        Assert.Equal(HttpStatusCode.TooManyRequests, refused.StatusCode);
        Assert.True(refused.Headers.RetryAfter?.Delta > TimeSpan.Zero);
        Assert.Equal(HttpStatusCode.OK, (await TryLoginAsync(new TestClient(app))).StatusCode);
    }

    [Fact]
    public async Task A_visitor_cannot_pick_their_own_address()
    {
        var client = new TestClient(app);
        await UseUpAsync(client, "198.51.100.1");

        Assert.Equal(HttpStatusCode.TooManyRequests, (await TryLoginAsync(client, "198.51.100.2")).StatusCode);
    }

    [Fact]
    public async Task Behind_a_trusted_proxy_every_visitor_has_their_own_allowance()
    {
        var proxy = new TestClient(app, "192.0.2.10");
        await UseUpAsync(proxy, "198.51.100.10");

        Assert.Equal(HttpStatusCode.TooManyRequests, (await TryLoginAsync(proxy, "198.51.100.10")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await TryLoginAsync(proxy, "198.51.100.11")).StatusCode);
    }

    [Fact]
    public async Task One_ipv6_network_is_one_visitor()
    {
        await UseUpAsync(new TestClient(app, "2001:db8:1:1::1"));

        Assert.Equal(HttpStatusCode.TooManyRequests,
            (await TryLoginAsync(new TestClient(app, "2001:db8:1:1:ffff::2"))).StatusCode);
    }

    [Fact]
    public void Every_public_form_post_is_limited()
    {
        // the global limit covers these: a signed-in host running a meeting, and marking a chat as read
        string[] exempt =
        [
            "Meeting.Leave", "Meeting.Admit", "Meeting.Remove", "Meeting.Lock", "Meeting.Mute", "Meeting.Chat", "Meeting.Speak",
            "Meeting.RecordingStart", "Meeting.RecordingChunk", "Meeting.RecordingFinish", "Meeting.End",
            "SupportChat.Read"
        ];

        var unlimited = typeof(Program).Assembly.GetTypes()
            .Where(t => t.Namespace == "TalkifySite.Web.Controllers" && typeof(ControllerBase).IsAssignableFrom(t))
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(m => m.GetCustomAttributes<Microsoft.AspNetCore.Mvc.HttpPostAttribute>().Any() &&
                        !m.GetCustomAttributes<EnableRateLimitingAttribute>().Any())
            .Select(m => $"{m.DeclaringType!.Name.Replace("Controller", "")}.{m.Name}")
            .Except(exempt);

        Assert.Empty(unlimited);
    }
}
