using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TalkifySite.Application.DTOs.Payment;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Generators;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Order;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Order;
using TalkifySite.Domain.ViewModels.Setting;
using OrderEntity = TalkifySite.Domain.Models.Order.Order;
using PaymentRequestEntity = TalkifySite.Domain.Models.PaymentRequest.PaymentRequest;

namespace TalkifySite.Application.Services.Implementations;

public class OfficialInvoiceService(
    IOfficialInvoiceRepository invoices,
    IOrderRepository orders,
    ISettingRepository settings,
    ISettingService siteSettings,
    IUserRepository users,
    IWalletRepository wallets,
    IWalletTransactionRepository walletTransactions,
    IPaymentRequestRepository paymentRequests,
    IPaymentGatewayRepository gateways,
    INotificationService notifications,
    IAdminNotificationService adminNotifications,
    ILogger<OfficialInvoiceService> logger) : IOfficialInvoiceService
{
    private const string AlreadyRequested = "برای این خرید قبلاً درخواست فاکتور رسمی ثبت شده است.";
    private const string NotAvailable = "برای این سفارش فاکتور رسمی صادر نمی‌شود.";

    #region Userpanel

    public async Task FillAsync(int userId, IReadOnlyCollection<ClientOrderViewModel> list)
    {
        if (list.Count == 0) return;

        var ids = list.Select(x => x.Id).ToList();
        // without the PDF bytes
        var requested = (await invoices.GetAllAsync(x => new
            {
                x.Id, x.OrderId, x.TaxPercent, x.Amount, x.GeneratedDate, x.DownloadedDate
            }, x => x.UserId == userId && ids.Contains(x.OrderId)))
            .ToDictionary(x => x.OrderId);
        var percent = await TaxPercentAsync();
        var buyer = await GetBuyerDetailsAsync(userId);

        foreach (var order in list)
        {
            if (requested.TryGetValue(order.Id, out var r))
                order.OfficialInvoice = new OrderOfficialInvoice
                {
                    RequestId = r.Id, Fee = r.Amount, TaxPercent = r.TaxPercent,
                    Status = r.DownloadedDate is not null ? OfficialInvoiceStatus.Downloaded
                        : r.GeneratedDate is not null ? OfficialInvoiceStatus.Ready : OfficialInvoiceStatus.Waiting
                };
            else if (FeeOf(order.FinalAmount, order.TaxPercent, order.TaxAmount, percent) is { } due)
                order.OfficialInvoice = new OrderOfficialInvoice { Fee = due.Fee, TaxPercent = due.Percent, Buyer = buyer };
        }
    }

    public async Task<Result<OfficialInvoiceQuoteViewModel>> QuoteAsync(int userId, int orderId)
    {
        var due = await DueAsync(userId, orderId);
        if (due.IsFailure) return Result.Failure<OfficialInvoiceQuoteViewModel>(due.Message!);

        var (order, percent, fee) = due.Value;
        return new OfficialInvoiceQuoteViewModel
        {
            Order = new ClientOrderViewModel
            {
                Id = order.Id, TrackingCode = order.TrackingCode, PlanTitle = order.PlanTitle, LengthTitle = order.LengthTitle,
                PlanPrice = order.PlanPrice, DiscountAmount = order.DiscountAmount, TaxPercent = order.TaxPercent,
                TaxAmount = order.TaxAmount, FinalAmount = order.FinalAmount, CreatedDate = order.CreatedDate
            },
            TaxPercent = percent,
            Fee = fee,
            WalletBalance = (await wallets.FirstOrDefaultAsync(w => w.UserId == userId))?.Balance ?? 0
        };
    }

    public async Task<Result> PayWithWalletAsync(int userId, int orderId, string? ip)
    {
        var due = await DueAsync(userId, orderId);
        if (due.IsFailure) return Result.Failure(due.Message!);

        var (order, percent, fee) = due.Value;
        var wallet = await wallets.GetOrCreateAsync(userId);
        return await FileAsync(order, percent, fee, wallet, ip, paymentRequestId: null);
    }

    public async Task<Result<RegisterChargeWalletDto>> CreateGatewayPaymentAsync(int userId, int orderId, short gatewayId, string? ip, bool useWallet = false)
    {
        var due = await DueAsync(userId, orderId);
        if (due.IsFailure) return Result.Failure<RegisterChargeWalletDto>(due.Message!);
        var (order, percent, fee) = due.Value;

        var gateway = await gateways.FirstOrDefaultAsync(g => g.Id == gatewayId && g.IsActive && !g.IsDeleted);
        if (gateway is null) return Result.Failure<RegisterChargeWalletDto>(ErrorMessages.PaymentGatewayNotFound);

        var wallet = await wallets.GetOrCreateAsync(userId);
        var fromWallet = useWallet ? wallet.Balance : 0;
        var fromBank = fee - fromWallet;
        if (fromBank <= 0) return Result.Failure<RegisterChargeWalletDto>("موجودی کیف پول برای این پرداخت کافی است؛ پرداخت با کیف پول را انتخاب کنید.");

        // same road as a plan purchase: the bank charges the wallet, the fee is taken out of it afterwards
        var transaction = new WalletTransaction
        {
            Wallet = wallet, UserId = userId, Type = WalletTransactionType.Deposit, Status = WalletTransactionStatus.Pending,
            Case = WalletTransactionCase.ChargeWallet, Price = fromBank, BalanceBefore = wallet.Balance, BalanceAfter = wallet.Balance,
            TrackingCode = ShortLinkGenerators.GenerateBuyPlanTrackingCode(), ExpireTime = DateTime.Now.AddMinutes(30), IP = ip,
            Description = $"پرداخت اینترنتی فاکتور رسمی سفارش {order.TrackingCode}"
        };
        await walletTransactions.InsertAsync(transaction);

        var request = new PaymentRequestEntity
        {
            UserId = userId, Wallet = wallet, WalletTransaction = transaction, Price = fromBank, WalletPaymentAmount = fromWallet,
            OrderTotalAmount = fee, Type = PaymentRequestType.OfficialInvoice, GatewayId = gatewayId,
            AdditionalData = JsonSerializer.Serialize(new PaymentData(order.Id, percent))
        };
        await paymentRequests.InsertAsync(request);
        await paymentRequests.SaveChangesAsync();

        return new RegisterChargeWalletDto { UserId = userId, PaymentRequestId = request.Id };
    }

    public async Task<Result> CompleteAfterPaymentAsync(Guid paymentRequestId)
    {
        var request = await paymentRequests.FirstOrDefaultAsync(x => x.Id == paymentRequestId);
        if (request is null || request.Type != PaymentRequestType.OfficialInvoice || !request.Payed || string.IsNullOrEmpty(request.AdditionalData))
            return Result.Failure(ErrorMessages.PaymentDiscrepancyOfInformationError);

        if (request.OrderId.HasValue) return Result.Success();

        var data = JsonSerializer.Deserialize<PaymentData>(request.AdditionalData);
        var order = data is null ? null : await orders.FirstOrDefaultAsync(x => x.Id == data.OrderId && x.UserId == request.UserId && !x.IsDeleted);
        var wallet = await wallets.FirstOrDefaultAsync(w => w.Id == request.WalletId);
        if (order is null || wallet is null || request.Price + (request.WalletPaymentAmount ?? 0) != request.OrderTotalAmount)
            return Result.Failure(ErrorMessages.OrderFailedMoneyInWallet);

        return await FileAsync(order, data!.TaxPercent, request.OrderTotalAmount, wallet, request.WalletTransaction?.IP, request.Id);
    }

    public async Task<Result<(byte[] Pdf, string TrackingCode)>> DownloadAsync(int userId, int id) =>
        await invoices.RunExclusiveAsync($"official-invoice-{id}", async () =>
        {
            var invoice = await invoices.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && !x.IsDeleted, null, default, "Order");
            if (invoice?.Pdf is null) return Result.Failure<(byte[], string)>(ErrorMessages.NotFoundError);
            if (invoice.DownloadedDate is not null) return Result.Failure<(byte[], string)>("این فاکتور قبلاً دریافت شده است.");

            invoice.DownloadedDate = DateTime.Now;
            await invoices.SaveChangesAsync();
            return Result.Success((invoice.Pdf, invoice.Order.TrackingCode));
        }, r => r.IsSuccess);

    #endregion

    #region Admin and the nightly job

    public async Task<Result> GenerateAsync(int id)
    {
        // one at a time: the job and an admin may ask at the same moment, and each invoice takes the next number
        var generated = await invoices.RunExclusiveAsync("official-invoice-number", async () =>
        {
            var invoice = await invoices.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, null, default, "Order");
            if (invoice is null) return Result.Failure<OfficialInvoice?>(ErrorMessages.NotFoundError);
            if (invoice.GeneratedDate is not null) return Result.Success<OfficialInvoice?>(null);

            var order = invoice.Order;
            var numbered = Filter.GenerateConditions<OfficialInvoice>();
            numbered.Add(x => x.Number != null);
            invoice.Number = (await invoices.MaxAsync(numbered, x => x.Number) ?? 0) + 1;
            invoice.Pdf = await RenderAsync(invoice.UserId, new InvoiceDocument("فاکتور رسمی", invoice.Number.ToString(), order.CreatedDate,
                $"{order.PlanTitle} - {order.LengthTitle}", order.PlanPrice, order.DiscountAmount,
                order.TaxAmount > 0 ? order.TaxAmount : invoice.Amount, Signed: true));
            invoice.GeneratedDate = DateTime.Now;
            await invoices.SaveChangesAsync();
            return Result.Success<OfficialInvoice?>(invoice);
        }, r => r.IsSuccess);

        if (generated.IsFailure) return Result.Failure(generated.Message!);

        if (generated.Value is { } ready)
            await notifications.CreateAsync(ready.UserId, Domain.Enums.Meeting.NotificationType.System, "فاکتور رسمی آماده است",
                "می‌توانید یک بار آن را از فهرست سفارش‌ها دریافت کنید.", "/Userpanel/Subscription/Orders");
        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    public async Task GeneratePendingAsync()
    {
        var pending = await invoices.GetAllAsync(x => x.Id, x => x.GeneratedDate == null && !x.IsDeleted);
        foreach (var id in pending)
        {
            // one bad invoice must not hold back the rest of the night
            try { await GenerateAsync(id); }
            catch (Exception exception) { logger.LogError(exception, "Official invoice {Id} was not generated", id); }
        }
    }

    public async Task<AdminFilterOfficialInvoiceViewModel> FilterAsync(AdminFilterOfficialInvoiceViewModel filter)
    {
        filter ??= new();
        var conditions = Filter.GenerateConditions<OfficialInvoice>();
        var sort = Filter.GenerateOrders<OfficialInvoice>();

        conditions.Add(x => !x.IsDeleted);
        if (filter.RequestId is { } id) conditions.Add(x => x.Id == id);
        if (!string.IsNullOrWhiteSpace(filter.Mobile))
        {
            var mobile = $"%{filter.Mobile.Trim()}%";
            conditions.Add(x => EF.Functions.Like(x.User.Mobile, mobile));
        }
        if (filter.Status == OfficialInvoiceStatus.Waiting) conditions.Add(x => x.GeneratedDate == null);
        if (filter.Status == OfficialInvoiceStatus.Ready) conditions.Add(x => x.GeneratedDate != null && x.DownloadedDate == null);
        if (filter.Status == OfficialInvoiceStatus.Downloaded) conditions.Add(x => x.DownloadedDate != null);
        sort.Add(x => x.CreatedDate, FilterOrderBy.Descending);

        await invoices.FilterAsync(filter, conditions, x => new AdminOfficialInvoiceViewModel
        {
            Id = x.Id, Number = x.Number, OrderId = x.OrderId, TrackingCode = x.Order.TrackingCode,
            UserName = (x.User.FirstName + " " + x.User.LastName).Trim(), UserMobile = x.User.Mobile,
            PlanTitle = x.Order.PlanTitle, Amount = x.Amount, CreatedDate = x.CreatedDate,
            GeneratedDate = x.GeneratedDate, DownloadedDate = x.DownloadedDate
        }, sort);
        return filter;
    }

    #endregion

    #region Buyer and paper

    public async Task<byte[]> RenderAsync(int userId, InvoiceDocument paper)
    {
        var user = await users.FirstOrDefaultAsync(x => x.Id == userId);
        var name = $"{user?.FirstName} {user?.LastName}".Trim();
        var buyer = new InvoiceBuyer(name.Length > 0 ? name : "مصرف کننده نهایی", user?.Mobile, await GetBuyerDetailsAsync(userId));
        return InvoicePdf.Build(paper, await siteSettings.GetSellerAsync(), buyer);
    }

    public async Task SaveBuyerDetailsAsync(int userId, TaxDetailsViewModel details)
    {
        var user = await users.FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return;
        user.NationalId = Clean(details.NationalId);
        user.EconomicCode = Clean(details.EconomicCode);
        user.RegistrationNumber = Clean(details.RegistrationNumber);
        user.Address = Clean(details.Address);
        user.PostalCode = Clean(details.PostalCode);
        user.TaxNumber = Clean(details.TaxNumber);
        await users.SaveChangesAsync();

        static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToEnglishNumbers();
    }

    public async Task<TaxDetailsViewModel> GetBuyerDetailsAsync(int userId)
    {
        var user = await users.FirstOrDefaultAsync(x => x.Id == userId);
        return new TaxDetailsViewModel
        {
            NationalId = user?.NationalId, EconomicCode = user?.EconomicCode, RegistrationNumber = user?.RegistrationNumber, Address = user?.Address, PostalCode = user?.PostalCode, TaxNumber = user?.TaxNumber
        };
    }

    #endregion

    #region Core

    private async Task<decimal> TaxPercentAsync() =>
        (await settings.GetAllAsync(x => x.TaxPercent, x => x.Id == 1)).FirstOrDefault();

    /// <summary>VAT on the order's price after discount; null when no official invoice is offered for it.</summary>
    private static (decimal Percent, decimal Fee)? FeeOf(decimal paid, decimal orderPercent, decimal orderTax, decimal sitePercent)
    {
        if (paid <= 0) return null;
        // VAT was paid at checkout: never charge it twice
        if (orderTax > 0) return (orderPercent, 0);
        return sitePercent > 0 ? (sitePercent, Vat.Of(paid, sitePercent)) : null;
    }

    private async Task<Result<(OrderEntity Order, decimal Percent, decimal Fee)>> DueAsync(int userId, int orderId)
    {
        var order = await orders.FirstOrDefaultAsync(x => x.Id == orderId && x.UserId == userId && !x.IsDeleted);
        if (order is null) return Result.Failure<(OrderEntity, decimal, decimal)>(ErrorMessages.NotFoundError);
        if (await invoices.AnyAsync(x => x.OrderId == orderId)) return Result.Failure<(OrderEntity, decimal, decimal)>(AlreadyRequested);

        return FeeOf(order.FinalAmount, order.TaxPercent, order.TaxAmount, await TaxPercentAsync()) is { } due
            ? Result.Success((order, due.Percent, due.Fee))
            : Result.Failure<(OrderEntity, decimal, decimal)>(NotAvailable);
    }

    /// <summary>Takes the fee out of the wallet and writes the request: all or nothing, one at a time per buyer.</summary>
    private async Task<Result> FileAsync(OrderEntity order, decimal percent, decimal fee, Wallet wallet, string? ip, Guid? paymentRequestId)
    {
        // the same lock as a purchase: both spend this wallet
        var filed = await invoices.RunExclusiveAsync($"plan-user-{order.UserId}", async () =>
        {
            if (await invoices.AnyAsync(x => x.OrderId == order.Id)) return Result.Failure<OfficialInvoice>(AlreadyRequested);
            if (fee > 0 && !await wallets.TryDebitAsync(wallet.Id, fee)) return Result.Failure<OfficialInvoice>("موجودی کیف پول کافی نیست.");

            var invoice = new OfficialInvoice { UserId = order.UserId, OrderId = order.Id, TaxPercent = percent, Amount = fee };
            if (fee > 0)
            {
                var after = await wallets.GetBalanceAsync(wallet.Id);
                invoice.WalletTransaction = new WalletTransaction
                {
                    WalletId = wallet.Id, UserId = order.UserId, Type = WalletTransactionType.Withdrawal,
                    Status = WalletTransactionStatus.Successful, Case = WalletTransactionCase.OfficialInvoice,
                    Price = fee, BalanceBefore = after + fee, BalanceAfter = after,
                    TrackingCode = ShortLinkGenerators.GenerateBuyPlanTrackingCode(), IP = ip,
                    Description = $"فاکتور رسمی سفارش {order.TrackingCode}"
                };
            }
            await invoices.InsertAsync(invoice);

            if (paymentRequestId is { } id)
            {
                var request = await paymentRequests.FirstOrDefaultAsync(x => x.Id == id);
                if (request is not null) request.OrderId = order.Id;
            }

            await invoices.SaveChangesAsync();
            return Result.Success(invoice);
        }, r => r.IsSuccess);
        if (filed.IsFailure) return Result.Failure(filed.Message!);

        await adminNotifications.OfficialInvoiceRequestedAsync(filed.Value, order.TrackingCode);
        return Result.Success("درخواست ثبت شد. فاکتور رسمی طی ۲۴ ساعت آینده آماده می‌شود.");
    }

    private sealed record PaymentData(int OrderId, decimal TaxPercent);

    #endregion
}
