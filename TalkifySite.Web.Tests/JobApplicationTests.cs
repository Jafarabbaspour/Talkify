using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.Models.JobOpportunities;
using TalkifySite.Domain.ViewModels.Client.Job;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class JobApplicationTests(AppFixture app)
{
    private Task<(int Id, string Slug)> JobAsync(DateTime? until = null, bool deleted = false) => app.DbAsync(async db =>
    {
        var job = new JobOpportunity
        {
            Title = "dev", Slug = "j" + Guid.NewGuid().ToString("N"), Description = "<p>x</p><script>alert(1)</script>",
            ExpirationDate = until, IsDeleted = deleted, CreatedDate = DateTime.Now
        };
        db.Add(job);
        await db.SaveChangesAsync();
        return (job.Id, job.Slug);
    });

    private Task<List<JobForm>> FormsAsync(int jobId) =>
        app.DbAsync(db => db.Set<JobForm>().Where(x => x.JobOpportunityId == jobId).ToListAsync());

    private async Task<bool> ApplyAsync(string slug, string phone)
    {
        using var scope = app.Services.CreateScope();
        return (await scope.ServiceProvider.GetRequiredService<IJobFormService>().FillJobFormAsync(slug,
            new ClientFillJobFormViewModel { Name = "n", PhoneNumber = phone, Description = "d" })).IsSuccess;
    }

    [Fact]
    public async Task A_visitor_reads_an_open_job_and_its_script_is_removed()
    {
        var (_, slug) = await JobAsync();

        var response = await new TestClient(app).Http.GetAsync($"/jobs/{slug}");
        var html = await response.Content.ReadAsStringAsync();

        Assert.True(response.StatusCode == HttpStatusCode.OK, app.Exceptions.Describe());
        Assert.DoesNotContain("<script>alert(1)</script>", html);
        Assert.Contains("__RequestVerificationToken", html);
    }

    [Fact]
    public async Task Closed_and_deleted_jobs_take_no_application()
    {
        foreach (var (id, slug) in new[] { await JobAsync(DateTime.Now.AddDays(-2)), await JobAsync(deleted: true) })
        {
            Assert.Equal(HttpStatusCode.NotFound, (await new TestClient(app).Http.GetAsync($"/jobs/{slug}")).StatusCode);
            Assert.False(await ApplyAsync(slug, "09120000000"));
            Assert.Empty(await FormsAsync(id));
        }
    }

    [Fact]
    public async Task One_phone_applies_once_even_at_the_same_moment_and_persian_digits_count()
    {
        var (id, slug) = await JobAsync(DateTime.Now.AddDays(3));

        var results = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Task.Run(() => ApplyAsync(slug, "۰۹۱۲۱۲۳۴۵۶۷"))));

        Assert.Equal(1, results.Count(x => x));
        Assert.False(await ApplyAsync(slug, "09121234567"));
        Assert.Equal("09121234567", Assert.Single(await FormsAsync(id)).PhoneNumber);
        Assert.False(await ApplyAsync(slug, "abc"));
    }

    [Fact]
    public async Task The_form_checks_the_captcha_and_only_admins_see_applications()
    {
        var (id, slug) = await JobAsync();
        await ApplyAsync(slug, "09121111111");
        var client = new TestClient(app);

        await app.UseCaptchaAsync(CaptchaType.MathCaptcha);
        try
        {
            await client.PostAsync($"/jobs/{slug}", ("Name", "n"), ("PhoneNumber", "09122222222"), ("Description", "d"));
            Assert.Single(await FormsAsync(id)); // no captcha answer
        }
        finally
        {
            await app.UseCaptchaAsync(CaptchaType.None);
        }

        await client.PostAsync($"/jobs/{slug}", ("Name", "n"), ("PhoneNumber", "09122222222"), ("Description", "d"));
        Assert.Equal(2, (await FormsAsync(id)).Count); // the same form passes once the captcha is off

        var visitor = await client.Http.GetAsync("/Admin/Job/Applications");
        Assert.NotEqual(HttpStatusCode.OK, visitor.StatusCode);

        var admin = await app.CreateUserAsync(roleId: 1);
        await client.LoginAsync(admin.Mobile);
        var page = await client.Http.GetAsync("/Admin/Job/Applications");
        Assert.True(page.StatusCode == HttpStatusCode.OK, app.Exceptions.Describe());
        Assert.Contains("09121111111", await page.Content.ReadAsStringAsync());
    }
}
