using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Seo;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Seo;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class SeoTests(AppFixture app)
{
    private async Task<T> AdminAsync<T>(Func<ISeoAdminService, Task<T>> action)
    {
        using var scope = app.Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<ISeoAdminService>());
    }

    [Fact]
    public async Task Robots_and_sitemap_list_public_pages_only()
    {
        var client = new TestClient(app);

        var robots = await client.Http.GetStringAsync("/robots.txt");
        Assert.Contains("Disallow: /userpanel", robots);
        Assert.Contains("Sitemap: https://localhost/sitemap.xml", robots);

        var sitemap = await client.Http.GetStringAsync("/sitemap.xml");
        foreach (var path in new[] { "/features", "/use-cases", "/pricing", "/blog", "/help-desk" })
            Assert.Contains($"<loc>https://localhost{path}</loc>", sitemap);
        foreach (var path in new[] { "/admin", "/userpanel", "/login", "/register", "/m/", "/r/" })
            Assert.DoesNotContain(path, sitemap, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Public_pages_carry_one_title_description_canonical_and_social_tags()
    {
        var html = WebUtility.HtmlDecode(await new TestClient(app).Http.GetStringAsync("/features"));

        Assert.Single(System.Text.RegularExpressions.Regex.Matches(html, "<title>"));
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(html, "name=\"description\""));
        Assert.Contains("<link rel=\"canonical\" href=\"https://localhost/features\">", html);
        Assert.Contains("property=\"og:title\"", html);
        Assert.Contains("application/ld+json", html);
    }

    [Theory]
    [InlineData("/login")]
    [InlineData("/register")]
    [InlineData("/m/abc")]
    [InlineData("/r/abc")]
    [InlineData("/w/abc")]
    public async Task Private_addresses_are_never_indexed(string path)
    {
        var response = await new TestClient(app).Http.GetAsync(path);
        Assert.Contains("noindex", string.Join(' ', response.Headers.GetValues("X-Robots-Tag")));
    }

    [Fact]
    public async Task Meeting_pages_may_use_camera_and_microphone()
    {
        var response = await new TestClient(app).Http.GetAsync("/");
        var policy = string.Join(' ', response.Headers.GetValues("Permissions-Policy"));
        Assert.Contains("camera=(self)", policy);
        Assert.Contains("microphone=(self)", policy);
        Assert.Contains("display-capture=(self)", policy);
    }

    [Fact]
    public async Task A_missing_page_shows_our_404_and_is_listed_for_the_admin()
    {
        var response = await new TestClient(app).Http.GetAsync("/no-such-page");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("صفحه پیدا نشد", WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
        Assert.True(await app.DbAsync(db => db.SeoNotFoundLogs.AnyAsync(x => x.Path == "/no-such-page")));
    }

    [Fact]
    public async Task An_admin_redirect_moves_the_old_address()
    {
        var saved = await AdminAsync(s => s.SaveRedirectAsync(new SeoRedirectViewModel
            { FromPath = "/old-offer", ToUrl = "/pricing", StatusCode = 301, IsActive = true }));
        Assert.True(saved.IsSuccess, saved.Message);

        var response = await new TestClient(app).Http.GetAsync("/old-offer?utm=1");

        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.Equal("/pricing?utm=1", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task A_renamed_article_keeps_its_old_address_working()
    {
        await AdminAsync(async s =>
        {
            await s.RegisterUrlChangeAsync(SeoPageDataFactory.ContentPath(SeoContentType.Blog, "old-slug"),
                SeoPageDataFactory.ContentPath(SeoContentType.Blog, "new-slug"));
            return true;
        });

        var response = await new TestClient(app).Http.GetAsync("/blog/old-slug");

        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.Equal("/blog/new-slug", response.Headers.Location!.ToString());
    }

    [Theory]
    [InlineData("Pages")]
    [InlineData("Global")]
    [InlineData("Templates")]
    [InlineData("Technical")]
    [InlineData("Sitemap")]
    [InlineData("Redirects")]
    [InlineData("Audit")]
    [InlineData("EditPage/1")]
    public async Task Admin_screens_open_for_an_admin_and_nobody_else(string screen)
    {
        var admin = await app.CreateUserAsync(roleId: 1);
        var client = new TestClient(app);
        await client.LoginAsync(admin.Mobile);

        var response = await client.Http.GetAsync("/Admin/Seo/" + screen);
        Assert.True(response.StatusCode == HttpStatusCode.OK,
            $"{(int)response.StatusCode} {app.Exceptions.Describe()}");

        var visitor = await new TestClient(app).Http.GetAsync("/Admin/Seo/" + screen);
        Assert.NotEqual(HttpStatusCode.OK, visitor.StatusCode);
    }
}
