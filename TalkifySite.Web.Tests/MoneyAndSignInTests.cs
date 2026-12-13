using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Strategies.Payment.Interface;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Models.PaymentGateway;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.ViewModels.PaymentRequest;
using TalkifySite.Domain.ViewModels.Admin.Role;
using TalkifySite.Domain.ViewModels.Client.User;

namespace TalkifySite.Web.Tests;

[Collection(AppCollection.Name)]
public sealed class MoneyAndSignInTests(AppFixture app)
{
    private async Task<T> InScopeAsync<T>(Func<IServiceProvider, Task<T>> action)
    {
        using var scope = app.Services.CreateScope();
        return await action(scope.ServiceProvider);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(8, 0)]
    [InlineData(8, 30_000)] // part from the wallet, the rest from the bank
    public async Task A_bank_callback_arriving_again_adds_the_money_and_the_order_once(int atOnce, int inWallet)
    {
        var user = await app.CreateUserAsync();
        var (gatewayId, itemId) = await app.DbAsync(async db =>
        {
            var gateway = new PaymentGateway
            {
                Title = "test " + Guid.NewGuid(), MerchantId = "m", TerminalId = "t", Image = "i.png",
                IsActive = true, CreatedDate = DateTime.Now
            };
            var plan = new Plan
            {
                Title = "Bank " + Guid.NewGuid(), CreatedDate = DateTime.Now,
                PlanItems =
                [
                    new PlanItem
                    {
                        Price = 100_000, CountOfUsers = 10, AllocatedSpace = "1", AdditionalInfo = "", MaxMeetingMinutes = 60,
                        PlanLength = PlanLength.OneMonth, CreatedDate = DateTime.Now
                    }
                ]
            };
            db.Add(gateway);
            db.Add(plan);
            if (inWallet > 0) db.Add(new Wallet { UserId = user.Id, Balance = inWallet });
            await db.SaveChangesAsync();
            return (gateway.Id, plan.PlanItems.Single().Id);
        });

        var registered = await InScopeAsync(s => s.GetRequiredService<IOrderService>()
            .CreateGatewayPaymentAsync(user.Id, itemId, null, gatewayId, null, useWallet: inWallet > 0));
        Assert.True(registered.IsSuccess, registered.Message);
        var id = registered.Value.PaymentRequestId;
        var price = await app.DbAsync(db => db.PaymentRequests.Where(x => x.Id == id).Select(x => x.Price).SingleAsync());
        Assert.Equal(100_000 - inWallet, price);

        Task<bool> Callback() => InScopeAsync(async s => (await s
            .GetRequiredKeyedService<IFinalizePaymentStrategy>(nameof(PaymentRequestType.Order).ToLowerInvariant())
            .FinalizePaymentAsync(new VerifyPaymentViewModel
                { RefId = "ref", Price = price, PaymentRequestId = id, RequestType = PaymentRequestType.Order })).IsSuccess);

        var results = await Task.WhenAll(Enumerable.Range(0, atOnce).Select(_ => Task.Run(Callback)));
        Assert.Contains(true, results);
        Assert.True(await Callback()); // the customer reloading the page later

        Assert.Equal(1, await app.DbAsync(db => db.Orders.CountAsync(x => x.UserId == user.Id)));
        Assert.Equal(0, await app.DbAsync(db => db.Set<Wallet>().Where(x => x.UserId == user.Id).Select(x => x.Balance).SingleAsync()));
        Assert.Equal(2, await app.DbAsync(db => db.Set<WalletTransaction>().CountAsync(x => x.UserId == user.Id)));
    }

    private async Task<string> CodeOfAsync(TalkifySite.Domain.Models.User.User user)
    {
        await InScopeAsync(s => s.GetRequiredService<IUserService>().LoginAsync(new LoginViewModel { PhoneNumber = user.Mobile }));
        return await app.DbAsync(db => db.Users.Where(x => x.Id == user.Id).Select(x => x.ActiveCode!).SingleAsync());
    }

    private Task<bool[]> ConfirmAtOnceAsync(int userId, string code, int times) =>
        Task.WhenAll(Enumerable.Range(0, times).Select(_ => Task.Run(() => InScopeAsync(async s =>
            (await s.GetRequiredService<IUserService>().ConfirmOtpCodeAsync(userId, code)).IsSuccess))));

    [Fact]
    public async Task Parallel_guesses_get_five_tries_in_total()
    {
        var user = await app.CreateUserAsync();
        var code = await CodeOfAsync(user);

        await ConfirmAtOnceAsync(user.Id, code == "000000" ? "000001" : "000000", 20);

        Assert.Equal(5, await app.DbAsync(db => db.Users.Where(x => x.Id == user.Id).Select(x => x.ActiveCodeAttempts).SingleAsync()));
        Assert.All(await ConfirmAtOnceAsync(user.Id, code, 1), ok => Assert.False(ok));
    }

    [Fact]
    public async Task One_code_signs_in_once_even_when_sent_many_times_at_once()
    {
        var user = await app.CreateUserAsync();
        var code = await CodeOfAsync(user);

        var results = await ConfirmAtOnceAsync(user.Id, code, 5);

        Assert.Equal(1, results.Count(x => x));
    }

    [Fact]
    public async Task The_invoice_form_pays_partly_from_the_wallet()
    {
        var user = await app.CreateUserAsync();
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);
        var (gatewayId, itemId) = await app.DbAsync(async db =>
        {
            var gateway = new PaymentGateway
            {
                Title = "test", Image = "a.webp", MerchantId = "test", TerminalId = "1", AdditionalData = "",
                GatewayType = Domain.Enums.PaymentGateway.PaymentGatewayType.Zibal, IsActive = true, CreatedDate = DateTime.Now
            };
            var plan = new Plan
            {
                Title = "Form " + Guid.NewGuid(), CreatedDate = DateTime.Now,
                PlanItems = [new PlanItem { Price = 100_000, CountOfUsers = 10, AllocatedSpace = "1", AdditionalInfo = "", PlanLength = PlanLength.OneMonth, CreatedDate = DateTime.Now }]
            };
            db.Add(gateway);
            db.Add(plan);
            db.Add(new Wallet { UserId = user.Id, Balance = 30_000 });
            await db.SaveChangesAsync();
            return (gateway.Id, plan.PlanItems.Single().Id);
        });
        Task<HttpResponseMessage> Pay() => client.PostAsync("/Userpanel/Subscription/Pay",
            ("id", itemId.ToString()), ("method", "split"), ("gatewayId", gatewayId.ToString()));

        var invoice = WebUtility.HtmlDecode(await client.Http.GetStringAsync($"/Userpanel/Subscription/Checkout/{itemId}"));
        Assert.Contains("مبلغ 30,000 تومان از کیف پول و مبلغ 70,000 تومان از طریق درگاه پرداخت نمایید", invoice);

        var paid = await Pay();
        Assert.StartsWith("/start-pay/", paid.Headers.Location?.ToString());
        var request = await app.DbAsync(db => db.PaymentRequests.SingleAsync(x => x.UserId == user.Id));
        Assert.Equal((70_000, 30_000, 100_000), (request.Price, request.WalletPaymentAmount, request.OrderTotalAmount));

        // once the order exists, opening the bank's return address again must still say it succeeded
        var finished = await InScopeAsync(s => s
            .GetRequiredKeyedService<IFinalizePaymentStrategy>(nameof(PaymentRequestType.Order).ToLowerInvariant())
            .FinalizePaymentAsync(new VerifyPaymentViewModel
                { RefId = "ref", Price = 70_000, PaymentRequestId = request.Id, RequestType = PaymentRequestType.Order }));
        Assert.True(finished.IsSuccess, finished.Message);
        var again = await client.Http.GetStringAsync($"/payment/Zibal/callback/{request.Id}?success=1");
        Assert.Contains("پرداخت موفق بود", again);
        Assert.DoesNotContain("/Userpanel", again);
    }

    [Fact]
    public async Task A_delegated_admin_cannot_give_themself_the_full_admin_role()
    {
        var user = await app.CreateUserAsync();

        var result = await InScopeAsync(s => s.GetRequiredService<IRoleService>()
            .SetRoleToUserAsync(new AdminSetRoleToUserViewModel { UserId = user.Id, RoleIds = "1" }, user.Id));

        Assert.True(result.IsFailure);
        Assert.False(await app.DbAsync(db => db.UserRoleMappings.AnyAsync(x => x.UserId == user.Id)));
    }

    [Theory]
    [InlineData("' OR '1'='1")]
    [InlineData("x'; DROP TABLE Users;--")]
    public async Task Injection_text_signs_nobody_in(string text)
    {
        var user = await app.CreateUserAsync();
        var client = new TestClient(app);

        var response = await client.PostAsync("/login", ("PhoneNumber", user.Mobile), ("Password", text), ("LoginType", "Password"));

        Assert.False(response.Headers.TryGetValues("Set-Cookie", out var cookies) &&
                     cookies.Any(x => x.StartsWith(".AspNetCore.Cookies", StringComparison.Ordinal)));
        Assert.True(await app.DbAsync(db => db.Users.AnyAsync(x => x.Id == user.Id)));
    }

    [Fact]
    public async Task A_file_that_is_not_a_real_image_is_refused()
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes("<script>alert(1)</script>".PadRight(2000, 'x'));
        var file = new FormFile(new MemoryStream(bytes), 0, bytes.Length, "f", "a.png")
            { Headers = new HeaderDictionary(), ContentType = "image/png" };

        Assert.False(TalkifySite.Application.Extensions.ImageExtensions.IsImage(file));
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Support_attaches_a_file_to_a_ticket_and_the_owner_downloads_it()
    {
        var owner = await app.CreateUserAsync();
        var admin = await app.CreateUserAsync(roleId: 1);
        var ticketId = await app.DbAsync(async db =>
        {
            if (!await db.TicketPriorities.AnyAsync())
            {
                db.Add(new TalkifySite.Domain.Models.Ticket.TicketPriority { Title = "t", CreatedDate = DateTime.Now });
                await db.SaveChangesAsync();
            }

            var ticket = new TalkifySite.Domain.Models.Ticket.Ticket
            {
                Title = "t", UserId = owner.Id, CreatedDate = DateTime.Now,
                PriorityId = await db.TicketPriorities.Select(x => x.Id).FirstAsync()
            };
            db.Add(ticket);
            await db.SaveChangesAsync();
            return ticket.Id;
        });

        var support = new TestClient(app);
        await support.LoginAsync(admin.Mobile);
        using var form = new MultipartFormDataContent
        {
            { new StringContent(await support.TokenAsync($"/Admin/Ticket/Detail/{ticketId}")), "__RequestVerificationToken" },
            { new StringContent(ticketId.ToString()), "TicketId" },
            { new StringContent("here it is"), "Message" },
            { new ByteArrayContent("%PDF-test"u8.ToArray()), "Attachment", "a.pdf" }
        };
        var sent = await support.Http.PostAsync("/Admin/Ticket/CreateTicketMessage", form);
        Assert.True(sent.StatusCode == HttpStatusCode.Redirect, $"{(int)sent.StatusCode} {app.Exceptions.Describe()}");
        var name = await app.DbAsync(db => db.TicketMessages.Where(x => x.TicketId == ticketId).Select(x => x.Attachment).SingleOrDefaultAsync());
        Assert.NotNull(name);

        var client = new TestClient(app);
        await client.LoginAsync(owner.Mobile);
        Assert.Equal("%PDF-test", await client.Http.GetStringAsync("/content/TicketMessage/" + name));

        File.Delete(Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "content", "TicketMessage", name));
    }
}
