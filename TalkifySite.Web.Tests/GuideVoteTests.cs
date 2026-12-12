using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Blog;
using TalkifySite.Domain.Models.Blog;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class GuideVoteTests(AppFixture app)
{
    private Task<(int Id, string Slug)> GuideAsync(BlogType type = BlogType.UserGuide) => app.DbAsync(async db =>
    {
        var slug = "g" + Guid.NewGuid().ToString("N");
        var blog = new Blog
        {
            Title = "guide", Slug = slug, ShortLink = slug[..8], ShortDescription = "s", Description = "d",
            BlogType = type, CreatedDate = DateTime.Now
        };
        db.Add(blog);
        await db.SaveChangesAsync();
        return (blog.Id, slug);
    });

    private Task<List<BlogLike>> VotesAsync(int blogId) =>
        app.DbAsync(db => db.BlogLikes.Where(x => x.BlogId == blogId).ToListAsync());

    private static async Task<HttpResponseMessage> VoteAsync(TestClient client, string slug, bool value) =>
        await client.PostAsync($"/help-desk/{slug}/useful", ("value", value.ToString()));

    [Fact]
    public async Task A_visitor_votes_once_and_may_change_the_answer()
    {
        var (id, slug) = await GuideAsync();
        var client = new TestClient(app);

        await VoteAsync(client, slug, true);
        await VoteAsync(client, slug, false);

        var vote = Assert.Single(await VotesAsync(id));
        Assert.False(vote.IsUseful);
        Assert.Null(vote.UserId);
    }

    [Fact]
    public async Task A_guide_without_a_category_opens()
    {
        var (_, slug) = await GuideAsync();

        var response = await new TestClient(app).Http.GetAsync($"/help-desk/{slug}");

        Assert.True(response.StatusCode == HttpStatusCode.OK, app.Exceptions.Describe());
    }

    [Fact]
    public async Task A_signed_in_user_has_their_own_vote()
    {
        var (id, slug) = await GuideAsync();
        var user = await app.CreateUserAsync();
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);

        await VoteAsync(client, slug, true);

        Assert.Equal(user.Id, Assert.Single(await VotesAsync(id)).UserId);
    }

    [Fact]
    public async Task Clicks_at_the_same_moment_count_once()
    {
        var (id, slug) = await GuideAsync();

        await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(async () =>
        {
            using var scope = app.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<IBlogService>().VoteGuideAsync(slug, null, "1.2.3.4", true);
        })));

        Assert.Single(await VotesAsync(id));
    }

    [Fact]
    public async Task A_vote_needs_the_form_token_and_a_guide()
    {
        var (id, slug) = await GuideAsync();
        var (articleId, article) = await GuideAsync(BlogType.Article);
        var client = new TestClient(app);

        var forged = await client.Http.PostAsync($"/help-desk/{slug}/useful",
            new FormUrlEncodedContent(new Dictionary<string, string> { ["value"] = "true" }));
        var wrongKind = await client.PostAsync($"/help-desk/{article}/useful", ("value", "true"));

        Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongKind.StatusCode);
        Assert.Empty(await VotesAsync(id));
        Assert.Empty(await VotesAsync(articleId));
    }
}
