using System.Net;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using TalkifySite.Domain.Models.UserActivities;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class UserActivityTests(AppFixture app)
{
    private Task<List<UserActivity>> RecordsAsync(int userId) =>
        app.Services.GetRequiredService<IMongoDatabase>().GetCollection<UserActivity>("UserActivities")
            .Find(x => x.UserId == userId).ToListAsync();

    private async Task<(TestClient Client, int Id, string Mobile)> SignedInAsync(short? roleId = null)
    {
        var user = await app.CreateUserAsync(roleId: roleId);
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);
        return (client, user.Id, user.Mobile);
    }

    [Fact]
    public async Task An_admin_action_is_recorded_with_its_user_status_and_name()
    {
        var (client, id, _) = await SignedInAsync(1);
        var request = new HttpRequestMessage(HttpMethod.Get, "/Admin/Job/DeleteOrRecoverApplication?id=999999");
        request.Headers.Add("X-Requested-With", "XMLHttpRequest");
        request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0 Safari/537.36");

        var response = await client.Http.SendAsync(request);

        var record = Assert.Single(await RecordsAsync(id));
        Assert.Equal((int)response.StatusCode, record.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.StartsWith("حذف و بازیابی درخواست همکاری", record.Description);
        Assert.Equal("Chrome", record.BrowserName);
    }

    [Fact]
    public async Task A_refused_request_is_recorded_and_public_pages_are_not()
    {
        var (client, id, _) = await SignedInAsync();

        await client.Http.GetAsync("/jobs");
        await client.Http.GetAsync("/Admin/UserActivity/List");

        var record = Assert.Single(await RecordsAsync(id));
        Assert.NotEqual(200, record.StatusCode);
    }

    [Fact]
    public async Task Passwords_and_tokens_are_not_stored()
    {
        var (client, id, _) = await SignedInAsync(1);

        await client.PostAsync("/Admin/User/Create", ("FirstName", "seen-value"), ("Password", "do-not-store-1"),
            ("RePassword", "do-not-store-2"), ("SecretKey", "do-not-store-3"));

        var record = Assert.Single(await RecordsAsync(id));
        Assert.Contains("seen-value", record.FormData);
        Assert.DoesNotContain("do-not-store", record.FormData);
        Assert.DoesNotContain("__RequestVerificationToken", record.FormData);
    }

    [Fact]
    public async Task An_admin_reads_the_list_and_the_detail()
    {
        var (client, id, mobile) = await SignedInAsync(1);
        await client.Http.GetAsync("/Admin/Blog/List");

        var list = await client.Http.GetAsync($"/Admin/UserActivity/List?Mobile={mobile}");
        var html = await list.Content.ReadAsStringAsync();
        var record = (await RecordsAsync(id)).First(x => x.Url!.Contains("/Blog/List", StringComparison.OrdinalIgnoreCase));
        var detail = await client.Http.GetAsync($"/Admin/UserActivity/Detail?id={record.Id}");

        Assert.Equal(200, record.StatusCode); // the article list renders with the vote counts
        Assert.True(list.StatusCode == HttpStatusCode.OK, app.Exceptions.Describe());
        Assert.Contains(mobile, html);
        Assert.Contains($"id={record.Id}", html.Replace("/Detail/", "/Detail?id="));
        Assert.True(detail.StatusCode == HttpStatusCode.OK, app.Exceptions.Describe());
    }
}
