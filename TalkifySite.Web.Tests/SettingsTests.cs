using System.Net;
using Microsoft.EntityFrameworkCore;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class SettingsTests(AppFixture app)
{
    private Task SetAsync(string? privacy, bool chat, string name = "Default", string favicon = "default-x.jpg") =>
        app.DbAsync(db => db.Settings.ExecuteUpdateAsync(s => s
            .SetProperty(x => x.Privacy, privacy).SetProperty(x => x.IsUserChatEnabled, chat)
            .SetProperty(x => x.SiteName, name).SetProperty(x => x.Favicon, favicon)));

    [Fact]
    public async Task Privacy_page_exists_only_once_the_admin_wrote_it()
    {
        var client = new TestClient(app);
        await SetAsync(null, true);
        Assert.Equal(HttpStatusCode.NotFound, (await client.Http.GetAsync("/privacy")).StatusCode);
        Assert.DoesNotContain("href=\"/privacy\"", await client.Http.GetStringAsync("/about"));

        await SetAsync("<p>ما داده‌ای نمی‌فروشیم.</p>", true);
        Assert.Contains("<p>ما داده‌ای نمی‌فروشیم.</p>", await client.Http.GetStringAsync("/privacy"));
        Assert.Contains("href=\"/privacy\"", await client.Http.GetStringAsync("/about"));
    }

    [Fact]
    public async Task Switching_private_messages_off_closes_them()
    {
        var user = await app.CreateUserAsync();
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);

        await SetAsync(null, false);
        Assert.Equal(HttpStatusCode.NotFound, (await client.Http.GetAsync("/Userpanel/Messages")).StatusCode);
        Assert.DoesNotContain("/Userpanel/Messages", await client.Http.GetStringAsync("/Userpanel/Profile"));

        await SetAsync(null, true);
        Assert.Equal(HttpStatusCode.OK, (await client.Http.GetAsync("/Userpanel/Messages")).StatusCode);
    }

    [Fact]
    public async Task Site_name_and_uploaded_icon_reach_the_page_head()
    {
        var client = new TestClient(app);
        await SetAsync(null, true, "Meetly", "abc.ico");
        var html = await client.Http.GetStringAsync("/about");
        Assert.Contains("| Meetly</title>", html);
        Assert.Contains("abc.ico", html);

        await SetAsync(null, true);
        Assert.Contains("favicon.svg", await client.Http.GetStringAsync("/about"));
    }

    [Fact]
    public async Task The_admin_form_saves_the_privacy_text_and_the_chat_switch()
    {
        var admin = await app.CreateUserAsync(roleId: 1);
        var client = new TestClient(app);
        await client.LoginAsync(admin.Mobile);
        await SetAsync(null, true);

        var response = await client.PostAsync("/Admin/Setting/UpdateSetting",
            ("SiteName", "Default"), ("Copyright", "c"), ("Rules", "<p>r</p>"), ("LogoName", "default-x.jpg"),
            ("FooterLogoName", "default-x.jpg"), ("FaviconName", "default-x.jpg"),
            ("Privacy", "<p>p</p>"), ("IsUserChatEnabled", "false"));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var saved = await app.DbAsync(db => db.Settings.AsNoTracking().SingleAsync());
        Assert.Equal("<p>p</p>", saved.Privacy);
        Assert.False(saved.IsUserChatEnabled);
        await SetAsync(null, true);
    }
}
