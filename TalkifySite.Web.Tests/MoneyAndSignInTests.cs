using TalkifySite.Domain.Shared;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Statics;
using Microsoft.AspNetCore.Hosting;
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
                Title = "test", Image = "a.webp", MerchantId = "test", TerminalId = "1",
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
    public async Task An_inactive_gateway_is_hidden_and_cannot_be_the_default()
    {
        var user = await app.CreateUserAsync();
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);
        var (on, off) = await app.DbAsync(async db =>
        {
            PaymentGateway Gateway(string title, bool active) => new()
            {
                Title = title, Image = "", MerchantId = "test", TerminalId = "1", IsActive = active,
                GatewayType = Domain.Enums.PaymentGateway.PaymentGatewayType.Zibal, CreatedDate = DateTime.Now
            };
            var active = Gateway("gw-on-" + Guid.NewGuid(), true);
            var inactive = Gateway("gw-off-" + Guid.NewGuid(), false);
            db.AddRange(active, inactive);
            await db.SaveChangesAsync();
            return (active, inactive);
        });

        var wallet = await client.Http.GetStringAsync("/Userpanel/Wallet");
        Assert.Contains(on.Title, wallet);
        Assert.DoesNotContain(off.Title, wallet);

        var admin = new TestClient(app);
        await admin.LoginAsync((await app.CreateUserAsync(roleId: 1)).Mobile);
        Task<HttpResponseMessage> MarkDefault(short id) => admin.PostAsync("/Admin/PaymentGateway/MarkAsDefault", ("id", id.ToString()));
        Task<HttpResponseMessage> Save(PaymentGateway g, string status, bool active) => admin.PostAsync("/Admin/PaymentGateway/Update",
            ("Id", g.Id.ToString()), ("Title", g.Title), ("MerchantId", "test"), ("TerminalId", "1"), ("ImageName", "a.webp"),
            ("GatewayType", g.GatewayType.ToString()), ("GatewayStatus", status), ("IsActive", active.ToString()));

        Assert.Equal(HttpStatusCode.BadRequest, (await MarkDefault(off.Id)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await MarkDefault(on.Id)).StatusCode);
        Assert.Equal(on.Id, await app.DbAsync(db => db.PaymentGateway.Where(x => x.IsDefault).Select(x => x.Id).SingleAsync()));

        var list = WebUtility.HtmlDecode(await admin.Http.GetStringAsync("/Admin/PaymentGateway/List"));
        Assert.Contains("SetDefaultGateway('/Admin/PaymentGateway/MarkAsDefault/" + off.Id, list);
        Assert.Contains("غیرفعال", list);
        Assert.DoesNotContain("MarkAsBackup", list);

        var form = await admin.Http.GetStringAsync($"/Admin/PaymentGateway/Update/{on.Id}");
        Assert.Contains("name=\"IsActive\"", form);
        Assert.DoesNotContain("AdditionalData", form);

        // the default cannot be switched off; another gateway can, and comes back
        Assert.Equal(HttpStatusCode.BadRequest, (await Save(on, "Default", false)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Save(off, "Other", true)).StatusCode);
        Assert.Contains(off.Title, await client.Http.GetStringAsync("/Userpanel/Wallet"));
        Assert.Equal(HttpStatusCode.OK, (await Save(off, "Other", false)).StatusCode);
        Assert.DoesNotContain(off.Title, await client.Http.GetStringAsync("/Userpanel/Wallet"));
    }

    [Fact]
    public async Task A_taxed_invoice_charges_the_tax_and_the_order_keeps_it()
    {
        var user = await app.CreateUserAsync();
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);
        var (gatewayId, itemId) = await app.DbAsync(async db =>
        {
            var gateway = new PaymentGateway
            {
                Title = "test", Image = "a.webp", MerchantId = "test", TerminalId = "1",
                GatewayType = Domain.Enums.PaymentGateway.PaymentGatewayType.Zibal, IsActive = true, CreatedDate = DateTime.Now
            };
            var plan = new Plan
            {
                Title = "Tax " + Guid.NewGuid(), CreatedDate = DateTime.Now,
                PlanItems = [new PlanItem { Price = 700_000, CountOfUsers = 10, AllocatedSpace = "1", AdditionalInfo = "", PlanLength = PlanLength.OneMonth, CreatedDate = DateTime.Now }]
            };
            db.Add(gateway);
            db.Add(plan);
            db.Add(new Wallet { UserId = user.Id, Balance = 30_000 });
            (await db.Settings.SingleAsync(x => x.Id == 1)).TaxPercent = 10;
            await db.SaveChangesAsync();
            return (gateway.Id, plan.PlanItems.Single().Id);
        });

        try
        {
            var page = WebUtility.HtmlDecode(await client.Http.GetStringAsync($"/Userpanel/Subscription/Checkout/{itemId}?tax=true"));
            Assert.Contains("مالیات بر ارزش افزوده", page);
            Assert.Contains("770,000", page);
            var pre = await client.Http.GetAsync($"/Userpanel/Subscription/PreInvoice/{itemId}?tax=true");
            Assert.Equal("application/pdf", pre.Content.Headers.ContentType?.MediaType);

            var paid = await client.PostAsync("/Userpanel/Subscription/Pay",
                ("id", itemId.ToString()), ("method", "split"), ("gatewayId", gatewayId.ToString()), ("tax", "true"));
            Assert.StartsWith("/start-pay/", paid.Headers.Location?.ToString());
            var request = await app.DbAsync(db => db.PaymentRequests.SingleAsync(x => x.UserId == user.Id));
            Assert.Equal((740_000, 30_000, 770_000), (request.Price, request.WalletPaymentAmount, request.OrderTotalAmount));

            var finished = await InScopeAsync(s => s
                .GetRequiredKeyedService<IFinalizePaymentStrategy>(nameof(PaymentRequestType.Order).ToLowerInvariant())
                .FinalizePaymentAsync(new VerifyPaymentViewModel
                    { RefId = "ref", Price = 740_000, PaymentRequestId = request.Id, RequestType = PaymentRequestType.Order }));
            Assert.True(finished.IsSuccess, finished.Message);
            var order = await app.DbAsync(db => db.Orders.SingleAsync(x => x.UserId == user.Id));
            Assert.Equal((10, 70_000, 770_000), (order.TaxPercent, order.TaxAmount, order.FinalAmount));

            // VAT was paid at checkout: the official invoice costs nothing more
            var quote = await InScopeAsync(s => s.GetRequiredService<IOfficialInvoiceService>().QuoteAsync(user.Id, order.Id));
            Assert.Equal((0m, 10m), (quote.Value.Fee, quote.Value.TaxPercent));
            var invoice = await client.Http.GetAsync($"/Userpanel/Subscription/Receipt/{order.Id}");
            Assert.Equal("application/pdf", invoice.Content.Headers.ContentType?.MediaType);
        }
        finally
        {
            await app.DbAsync(async db =>
            {
                (await db.Settings.SingleAsync(x => x.Id == 1)).TaxPercent = 0;
                return await db.SaveChangesAsync();
            });
        }
    }

    [Fact]
    public async Task An_official_invoice_is_paid_for_once_generated_and_downloaded_once()
    {
        var user = await app.CreateUserAsync();
        var client = new TestClient(app);
        await client.LoginAsync(user.Mobile);
        var (gatewayId, itemId) = await app.DbAsync(async db =>
        {
            var gateway = new PaymentGateway
            {
                Title = "test", Image = "a.webp", MerchantId = "test", TerminalId = "1",
                GatewayType = Domain.Enums.PaymentGateway.PaymentGatewayType.Zibal, IsActive = true, CreatedDate = DateTime.Now
            };
            var plan = new Plan
            {
                Title = "Official " + Guid.NewGuid(), CreatedDate = DateTime.Now,
                PlanItems = [new PlanItem { Price = 700_000, CountOfUsers = 10, AllocatedSpace = "1", AdditionalInfo = "", PlanLength = PlanLength.OneMonth, CreatedDate = DateTime.Now }]
            };
            db.Add(gateway);
            db.Add(plan);
            db.Add(new Wallet { UserId = user.Id, Balance = 730_000 });
            db.Add(new TalkifySite.Domain.Models.Setting.TaxInfo { Name = "Seller", Signature = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==") });
            await db.SaveChangesAsync();
            return (gateway.Id, plan.PlanItems.Single().Id);
        });
        var bought = await InScopeAsync(s => s.GetRequiredService<IOrderService>().BuyWithWalletAsync(user.Id, itemId, null, null));
        Assert.True(bought.IsSuccess, bought.Message);
        var orderId = await app.DbAsync(db => db.Orders.Where(x => x.UserId == user.Id).Select(x => x.Id).SingleAsync());
        await app.DbAsync(async db =>
        {
            (await db.Settings.SingleAsync(x => x.Id == 1)).TaxPercent = 10;
            return await db.SaveChangesAsync();
        });

        try
        {
            var orders = WebUtility.HtmlDecode(await client.Http.GetStringAsync("/Userpanel/Subscription/Orders"));
            // the modal on the list asks for the legal details
            Assert.Contains($"/Userpanel/Subscription/OfficialInvoiceDetails/{orderId}", orders);
            Assert.Contains("name=\"NationalId\"", orders);
            var page = WebUtility.HtmlDecode(await client.Http.GetStringAsync($"/Userpanel/Subscription/OfficialInvoice/{orderId}"));
            Assert.Contains("70,000", page);
            Assert.Contains("۲۴ ساعت", page);

            // the modal's button: details first (none are required), then the payment page
            var details = await client.PostAsync($"/Userpanel/Subscription/OfficialInvoiceDetails/{orderId}",
                ("NationalId", "۱۲۳۴۵۶۷۸۹۰"), ("Address", "Tehran"), ("PostalCode", "1234567890"));
            Assert.EndsWith($"/Userpanel/Subscription/OfficialInvoice/{orderId}", details.Headers.Location?.ToString());

            // 30,000 left in the wallet, the other 40,000 from the bank
            var paid = await client.PostAsync($"/Userpanel/Subscription/PayOfficialInvoice/{orderId}",
                ("method", "split"), ("gatewayId", gatewayId.ToString()));
            Assert.StartsWith("/start-pay/", paid.Headers.Location?.ToString());
            // what the buyer typed is now on the account, in English digits
            var saved = await app.DbAsync(db => db.Users.SingleAsync(x => x.Id == user.Id));
            Assert.Equal(("1234567890", "Tehran", null), (saved.NationalId, saved.Address, saved.EconomicCode));
            var request = await app.DbAsync(db => db.PaymentRequests.SingleAsync(x => x.UserId == user.Id));
            Assert.Equal((40_000, 30_000, 70_000), (request.Price, request.WalletPaymentAmount, request.OrderTotalAmount));

            var finished = await InScopeAsync(s => s
                .GetRequiredKeyedService<IFinalizePaymentStrategy>(nameof(PaymentRequestType.OfficialInvoice).ToLowerInvariant())
                .FinalizePaymentAsync(new VerifyPaymentViewModel
                    { RefId = "ref", Price = 40_000, PaymentRequestId = request.Id, RequestType = PaymentRequestType.OfficialInvoice }));
            Assert.True(finished.IsSuccess, finished.Message);

            var invoice = await app.DbAsync(db => db.OfficialInvoices.SingleAsync(x => x.OrderId == orderId));
            Assert.Equal((70_000, 10), (invoice.Amount, invoice.TaxPercent));
            Assert.Equal(0, await app.DbAsync(db => db.Wallets.Where(x => x.UserId == user.Id).Select(x => x.Balance).SingleAsync()));

            var again = await InScopeAsync(s => s.GetRequiredService<IOfficialInvoiceService>().PayWithWalletAsync(user.Id, orderId, null));
            Assert.True(again.IsFailure);

            // the night job
            await InScopeAsync(async s => { await s.GetRequiredService<IOfficialInvoiceService>().GeneratePendingAsync(); return true; });
            orders = await client.Http.GetStringAsync("/Userpanel/Subscription/Orders");
            Assert.Contains($"/Userpanel/Subscription/DownloadOfficialInvoice/{invoice.Id}", orders);

            var other = await app.CreateUserAsync();
            var stolen = await InScopeAsync(s => s.GetRequiredService<IOfficialInvoiceService>().DownloadAsync(other.Id, invoice.Id));
            Assert.True(stolen.IsFailure);

            var first = await client.PostAsync($"/Userpanel/Subscription/DownloadOfficialInvoice/{invoice.Id}");
            Assert.Equal("application/pdf", first.Content.Headers.ContentType?.MediaType);
            // the tax paid afterwards counts on the order too
            Assert.Contains("770,000", await client.Http.GetStringAsync($"/Userpanel/Subscription/Order/{orderId}"));

            // the next official invoice takes the next number, and the form shows what is already known
            await app.DbAsync(async db =>
            {
                (await db.Wallets.SingleAsync(x => x.UserId == user.Id)).Balance = 770_000;
                (await db.Orders.SingleAsync(x => x.Id == orderId)).CreatedDate = DateTime.Now.AddHours(-1);
                return await db.SaveChangesAsync();
            });
            var taxed = await InScopeAsync(s => s.GetRequiredService<IOrderService>().BuyWithWalletAsync(user.Id, itemId, null, null, withTax: true));
            Assert.True(taxed.IsSuccess, taxed.Message);
            var nextOrderId = await app.DbAsync(db => db.Orders.Where(x => x.UserId == user.Id && x.Id != orderId).Select(x => x.Id).SingleAsync());
            // the request was filed with the purchase, and the checkout form shows what the account knows
            Assert.True(await app.DbAsync(db => db.OfficialInvoices.AnyAsync(x => x.OrderId == nextOrderId && x.Amount == 0)));
            Assert.Contains(">Tehran</textarea>", await client.Http.GetStringAsync($"/Userpanel/Subscription/Checkout?id={itemId}&tax=true"));
            // an empty form is fine: the checkout comes back with the box ticked
            var confirmed = await client.PostAsync($"/Userpanel/Subscription/SaveBuyerDetails?id={itemId}");
            Assert.Contains("tax=true", confirmed.Headers.Location?.ToString(), StringComparison.OrdinalIgnoreCase);
            await InScopeAsync(async s => { await s.GetRequiredService<IOfficialInvoiceService>().GeneratePendingAsync(); return true; });
            var numbers = await app.DbAsync(db => db.OfficialInvoices.Where(x => x.UserId == user.Id).OrderBy(x => x.Id).Select(x => x.Number).ToListAsync());
            Assert.Equal(numbers[0] + 1, numbers[1]);

            var admin = new TestClient(app);
            await admin.LoginAsync((await app.CreateUserAsync(roleId: 1)).Mobile);
            var list = WebUtility.HtmlDecode(await admin.Http.GetStringAsync($"/Admin/OfficialInvoice/List?requestId={invoice.Id}"));
            Assert.Contains("دریافت شده", list);
            var report = WebUtility.HtmlDecode(await admin.Http.GetStringAsync("/Admin/Finance"));
            Assert.Contains("دریافتی فاکتور رسمی", report);
            var notifications = WebUtility.HtmlDecode(await admin.Http.GetStringAsync("/Admin/Notification/List"));
            Assert.Contains("درخواست فاکتور رسمی", notifications);
            Assert.Contains("مدیریت اطلاعات مالیاتی", WebUtility.HtmlDecode(await admin.Http.GetStringAsync("/Admin/TaxInfo/Update")));
            var second = await client.PostAsync($"/Userpanel/Subscription/DownloadOfficialInvoice/{invoice.Id}");
            Assert.Equal(HttpStatusCode.Redirect, second.StatusCode);
        }
        finally
        {
            await app.DbAsync(async db =>
            {
                (await db.Settings.SingleAsync(x => x.Id == 1)).TaxPercent = 0;
                return await db.SaveChangesAsync();
            });
        }
    }

    [Fact]
    public void An_invoice_takes_the_longest_details_a_form_allows()
    {
        var details = new TalkifySite.Domain.ViewModels.Setting.TaxDetailsViewModel
        {
            NationalId = new('1', 11), EconomicCode = new('2', 20), RegistrationNumber = new('3', 20),
            Address = new('ن', 500), PostalCode = new('4', 10), TaxNumber = new('X', 30)
        };
        var pdf = InvoicePdf.Build(new InvoiceDocument("فاکتور رسمی", "1", DateTime.Now, "طرح", 700_000, 0, 70_000, Signed: true),
            new InvoiceSeller(new('س', 200), new('5', 20), details, null),
            new InvoiceBuyer(new('خ', 100), "09120000000", details));
        Assert.NotEmpty(pdf);
    }

    [Fact]
    public async Task Only_a_real_png_becomes_the_seller_signature()
    {
        using var image = new SixLabors.ImageSharp.Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(64, 64);
        for (var x = 0; x < 64; x++)
        for (var y = 0; y < 64; y++)
            image[x, y] = new((byte)(x * 37 + y), (byte)(y * 11), (byte)(x * y), 255);
        using var png = new MemoryStream();
        using var jpeg = new MemoryStream();
        image.Save(png, new SixLabors.ImageSharp.Formats.Png.PngEncoder());
        image.Save(jpeg, new SixLabors.ImageSharp.Formats.Jpeg.JpegEncoder());

        Task<Result> Upload(MemoryStream bytes) => InScopeAsync(async s =>
        {
            var service = s.GetRequiredService<ISettingService>();
            var model = await service.GetTaxInfoAsync();
            model.SignatureFile = new FormFile(new MemoryStream(bytes.ToArray()), 0, bytes.Length, "f", "sign.png")
                { Headers = new HeaderDictionary(), ContentType = "image/png" };
            return await service.UpdateTaxInfoAsync(model);
        });
        Task<byte[]?> Saved() => app.DbAsync(db => db.TaxInfos.Select(x => x.Signature).FirstOrDefaultAsync());

        Task<int> ClearAsync() => app.DbAsync(db => db.TaxInfos.ExecuteDeleteAsync());

        await ClearAsync();

        // a jpeg that calls itself a png
        Assert.True((await Upload(jpeg)).IsFailure);
        Assert.Null(await Saved());

        Assert.True((await Upload(png)).IsSuccess);
        Assert.Equal(png.ToArray(), await Saved());

        await ClearAsync();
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
