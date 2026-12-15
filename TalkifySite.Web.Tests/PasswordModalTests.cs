using System.Net;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public class PasswordModalTests(AppFixture app)
{
    [Fact]
    public async Task The_password_is_changed_from_a_window_on_the_profile()
    {
        var user = await app.CreateUserAsync();
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);
        Task<HttpResponseMessage> Change(string current) => client.PostAsync("/Userpanel/Password/Change",
            ("Change.CurrentPassword", current), ("Change.NewPassword", "Other-Pass-12345"), ("Change.ConfirmNewPassword", "Other-Pass-12345"));
        async Task<string> Profile() => WebUtility.HtmlDecode(await client.Http.GetStringAsync("/Userpanel/Profile"));

        var refused = await Change("Wrong-Pass-12345");
        Assert.Equal("/Userpanel/Profile", refused.Headers.Location?.ToString());
        var page = await Profile();
        Assert.Contains("data-open=\"true\"", page);
        Assert.Contains("alert-danger", page);
        Assert.DoesNotContain("data-open=\"true\"", await Profile());

        Assert.Equal("/Userpanel/Profile", (await Change(TestData.Password)).Headers.Location?.ToString());
        Assert.DoesNotContain("alert-danger", await Profile());
        await new TestClient(app).LoginAsync(user.Mobile, "Other-Pass-12345");
    }
}
