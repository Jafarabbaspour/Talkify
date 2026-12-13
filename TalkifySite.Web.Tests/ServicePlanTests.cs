using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Models.Discount;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.ViewModels.Discount;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class ServicePlanTests(AppFixture app)
{
    private async Task<T> InScopeAsync<T>(Func<IServiceProvider, Task<T>> action)
    {
        using var scope = app.Services.CreateScope();
        return await action(scope.ServiceProvider);
    }

    private Task<PlanItem> ItemAsync(PlanProduct product, int users) => app.DbAsync(db => db.Set<PlanItem>().AsNoTracking()
        .Where(x => x.Plan.Product == product && x.CountOfUsers == users)
        .OrderBy(x => x.PlanLength).ThenBy(x => x.MaxCameras).FirstAsync());

    [Fact]
    public async Task The_price_list_is_seeded_and_only_webinars_are_half_price()
    {
        var plans = (await InScopeAsync(s => s.GetRequiredService<IPlanService>().ClientSidePlans())).ToList();

        Assert.Equal(92, plans.Single(x => x.Product == PlanProduct.Class).PlanItems.Count);
        Assert.Equal(36, plans.Single(x => x.Product == PlanProduct.Meeting).PlanItems.Count);
        var webinar = plans.Single(x => x.Product == PlanProduct.Webinar);
        Assert.Equal(37, webinar.PlanItems.Count);
        Assert.All(webinar.PlanItems, i => Assert.Equal(i.Price / 2m, i.DiscountAmount));
        Assert.All(plans.Where(x => x.Product != PlanProduct.Webinar).SelectMany(x => x.PlanItems),
            i => Assert.Equal(0, i.DiscountAmount));
    }

    [Fact]
    public async Task A_webinar_pass_sits_beside_the_subscription_and_pays_for_one_webinar()
    {
        var user = await app.CreateUserAsync();
        var monthly = await ItemAsync(PlanProduct.Class, 10);
        var pass = await ItemAsync(PlanProduct.Webinar, 1000);
        await app.DbAsync(async db =>
        {
            db.Add(new Wallet { UserId = user.Id, Balance = 100_000_000, CreatedDate = DateTime.Now });
            return await db.SaveChangesAsync();
        });

        foreach (var item in new[] { monthly, pass })
        {
            var bought = await InScopeAsync(s => s.GetRequiredService<IOrderService>().BuyWithWalletAsync(user.Id, item.Id, null, null));
            Assert.True(bought.IsSuccess, bought.Message);
        }

        var limits = await InScopeAsync(s => s.GetRequiredService<IMeetingService>().GetLimitsAsync(user.Id));
        Assert.Equal((10, 4), (limits.Capacity, limits.MaxCameras));
        var passId = Assert.Single(await PassesAsync()).UserPlanId;

        // the pass, not the 10-seat subscription, sets the webinar's size
        var made = await CreateAsync(passId);
        Assert.True(made.IsSuccess, made.Message);
        var meeting = await app.DbAsync(db => db.Meetings.AsNoTracking().SingleAsync(x => x.Code == made.Value));
        Assert.Equal((passId, 1000), (meeting.UserPlanId!.Value, meeting.MaxParticipants));
        Assert.Empty(await PassesAsync());
        Assert.True((await CreateAsync(passId)).IsFailure);

        var webinarId = await app.DbAsync(db => db.Webinars.Where(x => x.MeetingId == meeting.Id).Select(x => x.Id).SingleAsync());
        await InScopeAsync(s => s.GetRequiredService<IWebinarService>().CancelAsync(user.Id, webinarId));
        Assert.Single(await PassesAsync());

        // ending the webinar spends the pass, and its storage runs out a week later
        var again = await CreateAsync(passId);
        await InScopeAsync(s => s.GetRequiredService<IMeetingService>().EndAsync(again.Value, user.Id));
        var endsAt = await app.DbAsync(db => db.UserPlans.Where(x => x.Id == passId).Select(x => x.EndDate).SingleAsync());
        Assert.InRange(endsAt!.Value, DateTime.Now.AddDays(6), DateTime.Now.AddDays(8));
        Assert.Empty(await PassesAsync());

        Task<List<WebinarPass>> PassesAsync() => InScopeAsync(s => s.GetRequiredService<IMeetingService>().GetUnusedPassesAsync(user.Id));

        Task<Domain.Shared.Result<string>> CreateAsync(int id) => InScopeAsync(s => s.GetRequiredService<IWebinarService>()
            .CreateAsync(user.Id, new WebinarFormViewModel
            {
                Title = "w", Speaker = "s", Date = DateTime.Today.AddDays(2), Time = TimeSpan.FromHours(10), Capacity = 5000, PassId = id
            }));
    }

    [Fact]
    public async Task The_pages_that_show_plans_render()
    {
        var user = await app.CreateUserAsync(roleId: 1);
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);
        var pass = await ItemAsync(PlanProduct.Webinar, 1000);
        var plan = await app.DbAsync(db => db.Set<PlanItem>().Where(x => x.Id == pass.Id).Select(x => x.PlanId).SingleAsync());
        await app.DbAsync(async db =>
        {
            db.Add(new UserPlan { UserId = user.Id, PlanItemId = pass.Id, StartDate = DateTime.Now.AddMinutes(-1), CreatedDate = DateTime.Now });
            return await db.SaveChangesAsync();
        });

        foreach (var url in new[]
                 {
                     "/", "/Pricing", "/Userpanel/Subscription", "/Userpanel/Subscription/Plans", $"/Userpanel/Subscription/Checkout/{pass.Id}",
                     "/Userpanel/Webinars/New", $"/Admin/PlanItem/List?PlanId={plan}", $"/Admin/PlanItem/Create?PlanId={plan}",
                     $"/Admin/PlanItem/Update/{pass.Id}?PlanId={plan}", "/Admin/Plan/Create", $"/Admin/Plan/Update/{plan}",
                     "/Admin/Discount/SetPlanItemToDiscount?itemId=1&PriceFrom=1000000&PlanLength=6"
                 })
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            if (url.Contains("Create") || url.Contains("Update") || url.Contains("SetPlan"))
                request.Headers.Add("X-Requested-With", "XMLHttpRequest");
            var response = await client.Http.SendAsync(request);
            Assert.True(response.StatusCode == System.Net.HttpStatusCode.OK, $"{url} -> {(int)response.StatusCode}\n{app.Exceptions.Describe()}");
        }
    }

    [Fact]
    public async Task Choosing_a_discounts_plans_replaces_the_plans_and_keeps_its_users()
    {
        var user = await app.CreateUserAsync();
        var planIds = await app.DbAsync(db => db.Set<Plan>().Where(x => x.Product != PlanProduct.General).OrderBy(x => x.Product).Select(x => x.Id).ToListAsync());
        var discountId = await app.DbAsync(async db =>
        {
            var d = new Discount
            {
                Title = "t", Code = "C" + Guid.NewGuid().ToString("N")[..10], Percent = 10, IsActive = false, CreatedDate = DateTime.Now,
                DiscountUserMappings = [new DiscountUserMapping { UserId = user.Id, CreatedDate = DateTime.Now }],
                DiscountPlanMappings = [new DiscountPlanMapping { PlanId = planIds[0], CreatedDate = DateTime.Now }]
            };
            db.Add(d);
            await db.SaveChangesAsync();
            return d.Id;
        });

        var set = await InScopeAsync(s => s.GetRequiredService<IDiscountService>()
            .SetPlanToDiscountAsync(new SetPlanToDiscountViewModel { DiscountId = discountId, PlanIds = planIds[1].ToString() }));

        Assert.True(set.IsSuccess, set.Message);
        Assert.Equal([planIds[1]], await app.DbAsync(db => db.Set<DiscountPlanMapping>().Where(x => x.DiscountId == discountId).Select(x => x.PlanId).ToListAsync()));
        Assert.Equal(1, await app.DbAsync(db => db.Set<DiscountUserMapping>().CountAsync(x => x.DiscountId == discountId)));
    }
}
