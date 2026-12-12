using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Models.User;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class PasswordTests(AppFixture app)
{
    [Fact]
    public void A_hash_is_salted_and_verifies_only_its_own_password()
    {
        var first = TestData.Password.HashPassword();

        Assert.NotEqual(first, TestData.Password.HashPassword());
        Assert.True(TestData.Password.VerifyPassword(first));
        Assert.False("test-pass-12345".VerifyPassword(first));
        Assert.False(TestData.Password.VerifyPassword("not a hash"));
    }

    [Theory]
    [InlineData("1", false)]
    [InlineData("alllowercase", false)]
    [InlineData(TestData.Password, true)]
    public async Task An_admin_cannot_create_a_user_with_a_weak_password(string password, bool accepted)
    {
        var admin = new TestClient(app);
        await admin.LoginAsync((await app.CreateUserAsync(roleId: 1)).Mobile);
        var mobile = TestData.NewMobile();

        await admin.PostAsync("/Admin/User/Create",
            ("Mobile", mobile), ("FirstName", "New"), ("LastName", "User"), ("Password", password));

        Assert.Equal(accepted, await app.UserExistsAsync(mobile));
    }

    [Fact]
    public async Task Editing_a_user_keeps_the_password_when_left_empty_and_refuses_a_weak_one()
    {
        var admin = new TestClient(app);
        await admin.LoginAsync((await app.CreateUserAsync(roleId: 1)).Mobile);
        var user = await app.CreateUserAsync();

        foreach (var password in new[] { "", "1" })
            await admin.PostAsync("/Admin/User/Update", ("Id", user.Id.ToString()), ("Mobile", user.Mobile),
                ("FirstName", "Edited"), ("LastName", "User"), ("IsActive", "true"), ("Password", password));

        var stored = await app.DbAsync(db => db.Set<User>().AsNoTracking().SingleAsync(u => u.Id == user.Id));
        Assert.Equal("Edited", stored.FirstName);
        Assert.Equal(user.Password, stored.Password);
    }
}
