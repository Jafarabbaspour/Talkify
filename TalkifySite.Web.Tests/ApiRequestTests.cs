using System.Net;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Domain.Enums.Api;
using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.Enums.Notification;
using TalkifySite.Domain.Models.Api;
using TalkifySite.Domain.Models.Notification;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class ApiRequestTests(AppFixture app)
{
    private Task<ApiRequest> RowAsync(string mobile) =>
        app.DbAsync(db => db.ApiRequests.AsNoTracking().SingleAsync(x => x.Mobile == mobile));

    private static Task<HttpResponseMessage> SendAsync(TestClient visitor, string mobile, string text = "سایت دارم") =>
        visitor.PostAsync("/api-plans", ("Plan", "Lifetime"), ("Mobile", mobile), ("UserDescription", text));

    [Fact]
    public async Task A_guest_sends_a_request_and_the_admin_takes_it_to_a_signed_contract()
    {
        var mobile = TestData.NewMobile();
        Assert.Equal(HttpStatusCode.Redirect, (await SendAsync(new TestClient(app), mobile)).StatusCode);

        var row = await RowAsync(mobile);
        Assert.Equal((ApiPlanType.Lifetime, ApiRequestStatus.Pending, (int?)null),
            (row.Plan, row.ApiRequestStatus, row.UserId));

        var user = await app.CreateUserAsync(roleId: 1);
        var admin = new TestClient(app);
        await admin.LoginAsync(user.Mobile);
        var id = row.Id.ToString();

        var note = await app.DbAsync(db => db.Set<AdminNotification>().SingleAsync(x =>
            x.Type == AdminNotificationType.NewApiRequest && x.SourceId == id));
        var opened = await admin.Http.GetAsync($"/Admin/Notification/Open/{note.Id}");
        Assert.Equal($"/Admin/ApiRequest/List?requestId={id}", opened.Headers.Location?.ToString(), ignoreCase: true);

        // the list and both windows open
        foreach (var url in new[] { "/Admin/ApiRequest/List", $"/Admin/ApiRequest/List?requestId={id}", $"/Admin/ApiRequest/Sms?id={id}", $"/Admin/ApiRequest/Note?id={id}" })
        {
            var page = await admin.Http.GetAsync(url);
            Assert.True(page.StatusCode == HttpStatusCode.OK, $"{url}: {(int)page.StatusCode} {app.Exceptions.Describe()}");
            Assert.Contains(mobile, await page.Content.ReadAsStringAsync());
        }

        var sms = await admin.PostAsync("/Admin/ApiRequest/Sms", ("Id", id), ("SmsText", "سلام"));
        Assert.True(sms.IsSuccessStatusCode, app.Exceptions.Describe());
        Assert.Contains((mobile, "سلام"), app.Sms.Sent);
        row = await RowAsync(mobile);
        Assert.Equal((ApiRequestStatus.ConnectionWithUserEstablished, "سلام"), (row.ApiRequestStatus, row.SmsText));

        // signed needs both the amount and the details
        var half = await admin.PostAsync("/Admin/ApiRequest/Note",
            ("Id", id), ("Note", "n"), ("Status", "ContractSigned"), ("ContractAmount", "5000000"));
        Assert.Equal(HttpStatusCode.BadRequest, half.StatusCode);
        Assert.Null((await RowAsync(mobile)).Note);

        var signed = await admin.PostAsync("/Admin/ApiRequest/Note", ("Id", id), ("Note", "توافق شد"),
            ("Status", "ContractSigned"), ("ContractAmount", "5000000"), ("ContractDetails", "یک ساله"));
        Assert.True(signed.IsSuccessStatusCode, app.Exceptions.Describe());

        // a later message keeps the signed contract
        await admin.PostAsync("/Admin/ApiRequest/Sms", ("Id", id), ("SmsText", "تشکر"));
        row = await RowAsync(mobile);
        Assert.Equal((ApiRequestStatus.ContractSigned, 5000000L, "توافق شد", user.Id),
            (row.ApiRequestStatus, row.ContractAmount!.Value, row.Note, row.AdminId!.Value));
    }

    [Fact]
    public async Task The_form_keeps_out_bad_input_and_a_missing_captcha()
    {
        var mobile = TestData.NewMobile();
        Assert.Equal(HttpStatusCode.OK, (await SendAsync(new TestClient(app), "123")).StatusCode);

        await app.UseCaptchaAsync(CaptchaType.MathCaptcha);
        try
        {
            Assert.Equal(HttpStatusCode.OK, (await SendAsync(new TestClient(app), mobile)).StatusCode);
        }
        finally
        {
            await app.UseCaptchaAsync(CaptchaType.None);
        }

        Assert.False(await app.DbAsync(db => db.ApiRequests.AnyAsync(x => x.Mobile == mobile || x.Mobile == "123")));
        Assert.True(await app.DbAsync(db => db.CaptchaSettings.AnyAsync(x => x.CaptchaSection == CaptchaSection.ApiRequest)));
    }

    [Fact]
    public async Task The_home_and_plans_pages_lead_to_the_request_page()
    {
        var visitor = new TestClient(app);
        foreach (var url in new[] { "/", "/pricing" })
            Assert.Contains("href=\"/api-plans\"", await visitor.Http.GetStringAsync(url));
    }
}
