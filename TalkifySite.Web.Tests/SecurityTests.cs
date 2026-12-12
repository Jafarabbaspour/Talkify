using System.Net;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Extensions;
using TalkifySite.Web.ActionFilters;

namespace TalkifySite.Web.Tests;

/// <summary>Rules every controller must keep, including ones written later.</summary>
public sealed class SecurityConventionTests
{
    private static IEnumerable<(Type Controller, MethodInfo Action)> Actions() =>
        typeof(Program).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(Controller).IsAssignableFrom(t))
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => !m.IsSpecialName)
                .Select(m => (t, m)));

    private static bool Has<T>((Type Controller, MethodInfo Action) a) where T : Attribute =>
        a.Action.IsDefined(typeof(T), true) || a.Controller.IsDefined(typeof(T), true);

    private static string Name((Type Controller, MethodInfo Action) a) => $"{a.Controller.Name}.{a.Action.Name}";

    [Fact]
    public void Every_post_action_checks_the_antiforgery_token()
    {
        var open = Actions()
            .Where(a => a.Action.GetCustomAttributes<HttpMethodAttribute>().Any(h => h.HttpMethods.Any(v => v != "GET")))
            .Where(a => !Has<ValidateAntiForgeryTokenAttribute>(a) && !Has<AutoValidateAntiforgeryTokenAttribute>(a))
            .Select(Name).ToList();

        Assert.Empty(open);
    }

    [Fact]
    public void Every_admin_get_that_changes_data_accepts_only_the_panels_ajax()
    {
        var open = Actions()
            .Where(a => a.Controller.Namespace!.Contains("Areas.Admin"))
            .Where(a => new[] { "Delete", "Remove", "Toggle", "Recover" }.Any(a.Action.Name.Contains))
            .Where(a => !a.Action.GetCustomAttributes<HttpMethodAttribute>().Any(h => h.HttpMethods.Contains("POST")))
            .Where(a => !Has<RequireAjaxRequestAttribute>(a))
            .Select(Name).ToList();

        Assert.Empty(open);
    }

    [Fact]
    public void Every_panel_controller_requires_sign_in()
    {
        var open = typeof(Program).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(Controller).IsAssignableFrom(t) && t.Namespace!.Contains("Areas."))
            .Where(t => !t.IsDefined(typeof(AuthorizeAttribute), true) && !t.IsDefined(typeof(RequireAdminAttribute), true))
            .Select(t => t.Name).ToList();

        Assert.Empty(open);
    }

    [Fact]
    public async Task A_file_name_with_folders_cannot_delete_outside_its_folder()
    {
        var root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "content", "test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "uploads"));
        var victim = Path.Combine(root, "keep.txt");
        await File.WriteAllTextAsync(victim, "keep");
        try
        {
            var folder = "/content/" + Path.GetFileName(root) + "/uploads/";
            var upload = new FormFile(new MemoryStream([1, 2, 3]), 0, 3, "f", "a.pdf");

            var result = await upload.AddFilesToServer("new.pdf", folder, deleteFileName: "../keep.txt");

            Assert.True(result.IsSuccess, result.Message);
            Assert.True(File.Exists(victim));
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }
}

[Collection(AppCollection.Name)]
public sealed class AttackSurfaceTests(AppFixture app)
{
    [Fact]
    public async Task An_admin_delete_link_works_only_through_the_panels_own_ajax()
    {
        var admin = await app.CreateUserAsync(roleId: 1);
        var victim = await app.CreateUserAsync();
        var client = new TestClient(app);
        await client.LoginAsync(admin.Mobile);
        var url = $"/Admin/User/DeleteOrRecover/{victim.Id}";

        // what a link on another site does
        Assert.Equal(HttpStatusCode.BadRequest, (await client.Http.GetAsync(url)).StatusCode);
        Assert.False(await app.DbAsync(db => db.Users.Where(x => x.Id == victim.Id).Select(x => x.IsDeleted).SingleAsync()));

        var ajax = new HttpRequestMessage(HttpMethod.Get, url) { Headers = { { "X-Requested-With", "XMLHttpRequest" } } };
        Assert.Equal(HttpStatusCode.OK, (await client.Http.SendAsync(ajax)).StatusCode);
        Assert.True(await app.DbAsync(db => db.Users.Where(x => x.Id == victim.Id).Select(x => x.IsDeleted).SingleAsync()));
    }

    [Theory]
    [InlineData("/Admin/User/List")]
    [InlineData("/Admin/Role/List")]
    [InlineData("/Admin/Setting/UpdateSetting")]
    [InlineData("/Admin/Seo/Global")]
    [InlineData("/Admin/Finance/Index")]
    public async Task Admin_pages_are_closed_to_visitors_and_normal_users(string url)
    {
        var visitor = await new TestClient(app).Http.GetAsync(url);
        Assert.NotEqual(HttpStatusCode.OK, visitor.StatusCode);

        var user = await app.CreateUserAsync();
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);
        Assert.NotEqual(HttpStatusCode.OK, (await client.Http.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task A_ticket_attachment_goes_only_to_its_owner_and_support()
    {
        var owner = await app.CreateUserAsync();
        var stranger = await app.CreateUserAsync();
        var admin = await app.CreateUserAsync(roleId: 1);
        var name = Guid.NewGuid().ToString("N") + ".pdf";
        var folder = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "content", "TicketMessage");
        Directory.CreateDirectory(folder);
        await File.WriteAllTextAsync(Path.Combine(folder, name), "secret");
        if (!await app.DbAsync(db => db.TicketPriorities.AnyAsync()))
            await app.DbAsync(db => { db.Add(new TalkifySite.Domain.Models.Ticket.TicketPriority { Title = "t", CreatedDate = DateTime.Now }); return db.SaveChangesAsync(); });
        await app.DbAsync(async db =>
        {
            var ticket = new TalkifySite.Domain.Models.Ticket.Ticket
            {
                Title = "t", UserId = owner.Id, CreatedDate = DateTime.Now,
                PriorityId = await db.TicketPriorities.Select(x => x.Id).FirstAsync()
            };
            db.Add(new TalkifySite.Domain.Models.Ticket.TicketMessage
                { Ticket = ticket, SenderId = owner.Id, Message = "m", Attachment = name, CreatedDate = DateTime.Now });
            return await db.SaveChangesAsync();
        });
        var url = "/content/TicketMessage/" + name;

        async Task<HttpResponseMessage> As(string mobile)
        {
            var client = new TestClient(app);
            await client.LoginAsync(mobile);
            return await client.Http.GetAsync(url);
        }

        Assert.Equal("secret", await (await As(owner.Mobile)).Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, (await As(admin.Mobile)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await As(stranger.Mobile)).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await new TestClient(app).Http.GetAsync(url)).StatusCode);
        File.Delete(Path.Combine(folder, name));

        // closing is the page's post button: a link must not do it
        var id = await app.DbAsync(db => db.Tickets.Where(x => x.UserId == owner.Id).Select(x => x.Id).SingleAsync());
        var support = new TestClient(app);
        await support.LoginAsync(admin.Mobile);
        Assert.NotEqual(HttpStatusCode.OK, (await support.Http.GetAsync($"/Admin/Ticket/ToggleClose/{id}")).StatusCode);
        Assert.Contains($"formaction=\"/Admin/Ticket/ToggleClose/{id}\"", await support.Http.GetStringAsync($"/Admin/Ticket/Detail/{id}"));
        await support.PostAsync($"/Admin/Ticket/ToggleClose/{id}");
        Assert.Equal(TalkifySite.Domain.Enums.Ticket.TicketStatus.Closed,
            await app.DbAsync(db => db.Tickets.Where(x => x.Id == id).Select(x => x.TicketStatus).SingleAsync()));
    }

    [Fact]
    public async Task An_uploaded_svg_cannot_run_scripts()
    {
        var root = app.Services.GetRequiredService<IWebHostEnvironment>().WebRootPath;
        var file = Path.Combine(root, "content", "SocialMediaImage", "test-" + Guid.NewGuid().ToString("N") + ".svg");
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        await File.WriteAllTextAsync(file, "<svg xmlns='http://www.w3.org/2000/svg'/>");
        try
        {
            var response = await new TestClient(app).Http.GetAsync("/content/SocialMediaImage/" + Path.GetFileName(file));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("sandbox", string.Join(' ', response.Headers.GetValues("Content-Security-Policy")));
        }
        finally
        {
            File.Delete(file);
        }
    }
}
