using TalkifySite.Domain.ViewModels.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.ViewModels.Client.User;
using TalkifySite.Domain.ViewModels.Meeting;
using TalkifySite.Domain.ViewModels.Support;

namespace TalkifySite.Web.Tests;

/// <summary>Requests that arrive at the same moment, against a real SQL Server. Each has its own scope, as a request does.</summary>
[Collection(AppCollection.Name)]
public sealed class ConcurrencyTests(AppFixture app)
{
    private async Task<T[]> AtOnceAsync<T>(int count, Func<IServiceProvider, int, Task<T>> action)
    {
        var start = new TaskCompletionSource();
        var all = Enumerable.Range(0, count).Select(async i =>
        {
            using var scope = app.Services.CreateScope();
            await start.Task;
            return await action(scope.ServiceProvider, i);
        }).ToList();
        start.SetResult();
        return await Task.WhenAll(all);
    }

    private Task<int> WalletAsync(int userId, decimal balance) => app.DbAsync(async db =>
    {
        var wallet = new Wallet { UserId = userId, Balance = balance, CreatedDate = DateTime.Now };
        db.Add(wallet);
        await db.SaveChangesAsync();
        return wallet.Id;
    });

    private Task<decimal> BalanceAsync(int walletId) =>
        app.DbAsync(db => db.Set<Wallet>().Where(x => x.Id == walletId).Select(x => x.Balance).SingleAsync());

    [Theory]
    [InlineData(100_000)] // money for one
    [InlineData(500_000)] // money for five: a repeated click must still buy once
    public async Task Parallel_purchases_of_one_plan_make_one_order(int balance)
    {
        var user = await app.CreateUserAsync();
        var wallet = await WalletAsync(user.Id, balance);
        var item = await app.DbAsync(async db =>
        {
            var plan = new Plan
            {
                Title = "Test " + Guid.NewGuid(), Type = default, CreatedDate = DateTime.Now,
                PlanItems =
                [
                    new PlanItem
                    {
                        Price = 100_000, CountOfUsers = 10, AllocatedSpace = "1", AdditionalInfo = "", MaxMeetingMinutes = 60,
                        PlanLength = PlanLength.OneMonth, CreatedDate = DateTime.Now
                    }
                ]
            };
            db.Add(plan);
            await db.SaveChangesAsync();
            return plan.PlanItems.Single().Id;
        });

        var results = await AtOnceAsync(8, (services, _) =>
            services.GetRequiredService<IOrderService>().BuyWithWalletAsync(user.Id, item, null, null));

        Assert.Equal(1, results.Count(r => r.IsSuccess));
        Assert.Equal(balance - 100_000, await BalanceAsync(wallet));
        Assert.Equal(1, await app.DbAsync(db => db.Set<UserPlan>().CountAsync(x => x.UserId == user.Id)));
    }

    private async Task<string> WebinarAsync(int capacity)
    {
        var host = await app.CreateUserAsync();
        using var scope = app.Services.CreateScope();
        var created = await scope.ServiceProvider.GetRequiredService<IWebinarService>().CreateAsync(host.Id,
            new WebinarFormViewModel
            {
                Title = "w", Speaker = "s", Date = DateTime.Today.AddDays(2), Time = TimeSpan.FromHours(10),
                Capacity = capacity, DurationMinutes = 30
            });
        Assert.True(created.IsSuccess, created.Message);
        return created.Value;
    }

    private Task<int> RegistrationsAsync(string code) => app.DbAsync(db =>
        db.Set<WebinarRegistration>().CountAsync(x => x.Webinar.Meeting.Code == code));

    [Fact]
    public async Task A_webinar_is_never_overbooked()
    {
        var code = await WebinarAsync(3);

        var results = await AtOnceAsync(12, (services, i) => services.GetRequiredService<IWebinarService>()
            .RegisterAsync(code, new WebinarRegisterViewModel { Name = "a", Mobile = $"0912000{i:D4}" }));

        Assert.Equal(3, results.Count(r => r.IsSuccess));
        Assert.Equal(3, await RegistrationsAsync(code));
    }

    [Fact]
    public async Task One_mobile_takes_one_seat_and_nobody_gets_an_error()
    {
        var code = await WebinarAsync(10);

        var results = await AtOnceAsync(8, (services, _) => services.GetRequiredService<IWebinarService>()
            .RegisterAsync(code, new WebinarRegisterViewModel { Name = "a", Mobile = "09120009999" }));

        Assert.All(results, r => Assert.True(r.IsSuccess, r.Message));
        Assert.Equal(1, await RegistrationsAsync(code));
    }

    [Fact]
    public async Task One_mobile_gets_one_account()
    {
        var mobile = TestData.NewMobile();
        var sent = app.Sms.Sent.Count;

        await AtOnceAsync(8, (services, _) => services.GetRequiredService<IUserService>()
            .RegisterAsync(new RegisterViewModel { PhoneNumber = mobile }));

        Assert.Equal(1, await app.DbAsync(db => db.Users.CountAsync(x => x.Mobile == mobile)));
        Assert.Equal(sent + 1, app.Sms.Sent.Count);
    }

    [Fact]
    public async Task Asking_for_a_code_many_times_at_once_sends_one_sms()
    {
        var user = await app.CreateUserAsync();
        var sent = app.Sms.Sent.Count;

        var results = await AtOnceAsync(8, (services, _) => services.GetRequiredService<IUserService>()
            .LoginAsync(new LoginViewModel { PhoneNumber = user.Mobile }));

        Assert.All(results, r => Assert.True(r.IsSuccess, r.Message));
        Assert.Equal(sent + 1, app.Sms.Sent.Count);
    }

    [Fact]
    public async Task Approving_a_deposit_many_times_at_once_adds_the_money_once()
    {
        var user = await app.CreateUserAsync();
        var admin = await app.CreateUserAsync(roleId: 1);
        var wallet = await WalletAsync(user.Id, 0);
        var transaction = await app.DbAsync(async db =>
        {
            var row = new WalletTransaction
            {
                WalletId = wallet, UserId = user.Id, Type = WalletTransactionType.Deposit,
                Status = WalletTransactionStatus.Pending, Price = 50_000, TrackingCode = Guid.NewGuid().ToString("N")[..16],
                CreatedDate = DateTime.Now
            };
            db.Add(row);
            await db.SaveChangesAsync();
            return row.Id;
        });

        var results = await AtOnceAsync(8, (services, _) => services.GetRequiredService<IWalletService>()
            .ChangeTransactionStatusAsync(new AdminChangeWalletTransactionStatusViewModel
            {
                WalletTransactionId = transaction, AdminUserId = admin.Id, Status = WalletTransactionStatus.Successful,
                Description = "checked"
            }));

        Assert.Equal(1, results.Count(r => r.IsSuccess));
        Assert.Equal(50_000, await BalanceAsync(wallet));
    }

    [Fact]
    public async Task First_messages_sent_at_once_open_one_chat()
    {
        var a = await app.CreateUserAsync();
        var b = await app.CreateUserAsync();

        var results = await AtOnceAsync(6, (services, i) => services.GetRequiredService<IMessageService>()
            .SendAsync(i % 2 == 0 ? a.Id : b.Id, i % 2 == 0 ? b.Id : a.Id, "hi"));
        Assert.All(results, r => Assert.True(r.IsSuccess, r.Message));

        var visitor = new SupportVisitor(a.Id, null);
        var support = await AtOnceAsync(6, (services, _) =>
            services.GetRequiredService<ISupportChatService>().SendAsVisitorAsync(visitor, "help", null));
        Assert.All(support, r => Assert.True(r.IsSuccess, r.Message));
        Assert.Equal(1, support.Select(r => r.Value.ConversationId).Distinct().Count());
    }
}
