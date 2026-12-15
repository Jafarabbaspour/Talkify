using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TalkifySite.Application.DTOs.Payment;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Generators;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Discount;
using TalkifySite.Domain.ViewModels.Order;
using OrderEntity = TalkifySite.Domain.Models.Order.Order;
using PaymentRequestEntity = TalkifySite.Domain.Models.PaymentRequest.PaymentRequest;

namespace TalkifySite.Application.Services.Implementations;

public class OrderService(
    IOrderRepository orders,
    IPlanItemRepository planItems,
    IUserPlanRepository userPlans,
    IWalletRepository wallets,
    IWalletTransactionRepository walletTransactions,
    IPaymentRequestRepository paymentRequests,
    IPaymentGatewayRepository gateways,
    IDiscountService discounts,
    ISettingRepository settings,
    INotificationService notifications,
    IPaymentSmsService paymentSms,
    IAdminNotificationService adminNotifications,
    IOfficialInvoiceService officialInvoices,
    ILogger<OrderService> logger) : IOrderService
{
    #region Admin

    public async Task<Result<AdminFilterOrdersViewModel>> FilterAsync(AdminFilterOrdersViewModel filter)
    {
        filter ??= new();
        var conditions = Filter.GenerateConditions<OrderEntity>();
        var sort = Filter.GenerateOrders<OrderEntity>();

        conditions.Add(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(filter.TrackingCode))
        {
            var code = $"%{filter.TrackingCode.Trim()}%";
            conditions.Add(x => EF.Functions.Like(x.TrackingCode, code));
        }
        if (filter.UserId is not null) conditions.Add(x => x.UserId == filter.UserId);
        if (!string.IsNullOrWhiteSpace(filter.Mobile))
        {
            var mobile = $"%{filter.Mobile.Trim()}%";
            conditions.Add(x => EF.Functions.Like(x.User.Mobile, mobile));
        }
        if (filter.FromDate is not null) conditions.Add(x => x.CreatedDate >= filter.FromDate);
        if (filter.ToDate is not null) conditions.Add(x => x.CreatedDate < filter.ToDate.Value.Date.AddDays(1));
        if (filter.DiscountType is not null) conditions.Add(x => x.DiscountType == filter.DiscountType);
        sort.Add(x => x.CreatedDate, FilterOrderBy.Descending);

        await orders.FilterAsync(filter, conditions, x => new AdminOrderViewModel
        {
            Id = x.Id, TrackingCode = x.TrackingCode, UserId = x.UserId,
            UserName = (x.User.FirstName + " " + x.User.LastName).Trim(), UserMobile = x.User.Mobile,
            PlanTitle = x.PlanTitle, LengthTitle = x.LengthTitle, PlanPrice = x.PlanPrice, DiscountAmount = x.DiscountAmount,
            TaxPercent = x.TaxPercent, TaxAmount = x.TaxAmount, FinalAmount = x.FinalAmount, DiscountType = x.DiscountType, CreatedDate = x.CreatedDate, ExpireDate = x.ExpireDate
        }, sort);
        return filter;
    }

    public async Task<Result<OrderDetailViewModel>> GetDetailAsync(int orderId)
    {
        var o = await orders.FirstOrDefaultAsync(x => x.Id == orderId && !x.IsDeleted, null, default, "User", "DiscountCode", "WalletTransactions");
        if (o is null) return Result.Failure<OrderDetailViewModel>(ErrorMessages.NotFoundError);

        return new OrderDetailViewModel
        {
            Id = o.Id, TrackingCode = o.TrackingCode, UserId = o.UserId, UserName = $"{o.User.FirstName} {o.User.LastName}".Trim(),
            UserMobile = o.User.Mobile, PlanTitle = o.PlanTitle, LengthTitle = o.LengthTitle, PlanPrice = o.PlanPrice,
            DiscountAmount = o.DiscountAmount, TaxPercent = o.TaxPercent, TaxAmount = o.TaxAmount, FinalAmount = o.FinalAmount, DiscountType = o.DiscountType,
            CreatedDate = o.CreatedDate, StartDate = o.StartDate, ExpireDate = o.ExpireDate, DiscountCodeTitle = o.DiscountCode?.Title,
            Payments = o.WalletTransactions.OrderBy(t => t.CreatedDate).Select(t => new OrderPaymentLineViewModel
            {
                TrackingCode = t.TrackingCode, Type = t.Type, Status = t.Status, Price = t.Price, Date = t.CreatedDate, Description = t.Description
            }).ToList()
        };
    }

    #endregion

    #region Userpanel

    public async Task<List<ClientOrderViewModel>> GetUserOrdersAsync(int userId) =>
        (await orders.GetAllAsync(x => x.UserId == userId && !x.IsDeleted)).OrderByDescending(x => x.CreatedDate).Select(ToClient).ToList();

    public async Task<Result<ClientOrderViewModel>> GetUserOrderAsync(int userId, int orderId)
    {
        var o = await orders.FirstOrDefaultAsync(x => x.Id == orderId && x.UserId == userId && !x.IsDeleted);
        return o is null ? Result.Failure<ClientOrderViewModel>(ErrorMessages.NotFoundError) : ToClient(o);
    }

    public async Task<Result<CheckoutQuoteViewModel>> QuoteAsync(int userId, int planItemId, string? discountCode, bool withTax = false)
    {
        var item = await planItems.FirstOrDefaultAsync(x => x.Id == planItemId && !x.IsDeleted, null, default, "Plan");
        if (item is null || item.Plan.IsFree || item.Price <= 0)
            return Result.Failure<CheckoutQuoteViewModel>("این طرح قابل خرید نیست.");

        var quote = new CheckoutQuoteViewModel
        {
            PlanItemId = item.Id, PlanTitle = item.Plan.Title, LengthTitle = item.PlanLength.GetEnumName(), PlanPrice = item.Price,
            CountOfUsers = item.CountOfUsers, StorageMb = item.StorageMb, MaxMeetingMinutes = item.MaxMeetingMinutes,
            WalletBalance = (await wallets.FirstOrDefaultAsync(w => w.UserId == userId))?.Balance ?? 0
        };
        quote.TaxPercent = await TaxPercentAsync();
        quote.IsTaxed = withTax && quote.TaxPercent > 0;

        var now = DateTime.Now;
        var current = await userPlans.FirstOrDefaultAsync(x => x.UserId == userId && x.PlanItemId == item.Id && !x.IsDeleted
            && x.StartDate <= now && (x.EndDate == null || x.EndDate > now));
        quote.IsExtension = current is not null && item.Plan.Product != PlanProduct.Webinar;
        quote.CurrentEndDate = current?.EndDate;
        quote.IsPass = item.Plan.Product == PlanProduct.Webinar;
        quote.MaxCameras = item.MaxCameras;

        // a code that does not work is shown to the buyer, but the price stays what it was: no silent surprises
        var priced = await discounts.CalculateAsync(item.Id, userId, discountCode);
        if (priced.IsSuccess)
        {
            quote.DiscountAmount = priced.Value.DiscountAmount;
            quote.DiscountTitle = priced.Value.DiscountTitle;
            quote.DiscountCode = priced.Value.DiscountType == DiscountType.DiscountCode ? discountCode?.Trim() : null;
            if (!string.IsNullOrWhiteSpace(discountCode))
                quote.DiscountMessage = priced.Value.DiscountType == DiscountType.DiscountCode
                    ? $"کد تخفیف اعمال شد: {priced.Value.DiscountAmount:N0} تومان"
                    : "این کد از تخفیف خودکار کمتر است؛ تخفیف بهتر اعمال شد.";
        }
        else
        {
            var auto = await discounts.CalculateAsync(item.Id, userId, null);
            if (auto.IsSuccess) { quote.DiscountAmount = auto.Value.DiscountAmount; quote.DiscountTitle = auto.Value.DiscountTitle; }
            quote.DiscountMessage = priced.Message;
        }
        return quote;
    }

    public async Task<Result> BuyWithWalletAsync(int userId, int planItemId, string? discountCode, string? ip, bool withTax = false)
    {
        var priced = await PriceAsync(userId, planItemId, discountCode, withTax);
        if (priced.IsFailure) return Result.Failure(priced.Message!);

        var wallet = await wallets.GetOrCreateAsync(userId);
        var (item, calc, tax) = priced.Value;
        return await PlaceOrderAsync(userId, item, calc, tax, wallet, ip, paymentRequestId: null);
    }

    public async Task<Result<RegisterChargeWalletDto>> CreateGatewayPaymentAsync(int userId, int planItemId, string? discountCode, short gatewayId, string? ip, bool useWallet = false, bool withTax = false)
    {
        var priced = await PriceAsync(userId, planItemId, discountCode, withTax);
        if (priced.IsFailure) return Result.Failure<RegisterChargeWalletDto>(priced.Message!);
        var (item, calc, tax) = priced.Value;
        var total = calc.FinalAmount + tax.Amount;

        var gateway = await gateways.FirstOrDefaultAsync(g => g.Id == gatewayId && g.IsActive && !g.IsDeleted);
        if (gateway is null) return Result.Failure<RegisterChargeWalletDto>(ErrorMessages.PaymentGatewayNotFound);

        var wallet = await wallets.GetOrCreateAsync(userId);
        var fromWallet = useWallet ? wallet.Balance : 0;
        var fromBank = total - fromWallet;
        if (fromBank <= 0) return Result.Failure<RegisterChargeWalletDto>("موجودی کیف پول برای این خرید کافی است؛ پرداخت با کیف پول را انتخاب کنید.");

        // the bank charges the wallet with its share first; the whole price is taken out of the wallet afterwards (see CreateAfterPaymentAsync)
        var transaction = new WalletTransaction
        {
            Wallet = wallet, UserId = userId, Type = WalletTransactionType.Deposit, Status = WalletTransactionStatus.Pending,
            Case = WalletTransactionCase.ChargeWallet, Price = fromBank, BalanceBefore = wallet.Balance, BalanceAfter = wallet.Balance,
            TrackingCode = ShortLinkGenerators.GenerateBuyPlanTrackingCode(), ExpireTime = DateTime.Now.AddMinutes(30), IP = ip,
            Description = $"پرداخت اینترنتی {item.Plan.Title}"
        };
        await walletTransactions.InsertAsync(transaction);

        var request = new PaymentRequestEntity
        {
            UserId = userId, Wallet = wallet, WalletTransaction = transaction, Price = fromBank, WalletPaymentAmount = fromWallet,
            OrderTotalAmount = total, Type = PaymentRequestType.Order, GatewayId = gatewayId,
            AdditionalData = JsonSerializer.Serialize(new OrderPaymentData(item.Id, calc.PlanPrice, calc.DiscountAmount, calc.DiscountId, calc.DiscountType, tax.Percent, tax.Amount))
        };
        await paymentRequests.InsertAsync(request);
        await paymentRequests.SaveChangesAsync();

        return new RegisterChargeWalletDto { UserId = userId, PaymentRequestId = request.Id };
    }

    #endregion

    #region After the bank

    public async Task<Result> CreateAfterPaymentAsync(Guid paymentRequestId)
    {
        var request = await paymentRequests.FirstOrDefaultAsync(x => x.Id == paymentRequestId);
        if (request is null || request.Type != PaymentRequestType.Order || !request.Payed || string.IsNullOrEmpty(request.AdditionalData))
            return Result.Failure(ErrorMessages.PaymentDiscrepancyOfInformationError);

        // an order from this payment already exists: a second callback must not charge the wallet twice
        if (request.OrderId.HasValue) return Result.Success();

        OrderPaymentData? data;
        try { data = JsonSerializer.Deserialize<OrderPaymentData>(request.AdditionalData); }
        catch (JsonException) { data = null; }
        if (data is null) return Result.Failure(ErrorMessages.OrderFailedMoneyInWallet);

        var item = await planItems.FirstOrDefaultAsync(x => x.Id == data.PlanItemId && !x.IsDeleted, null, default, "Plan");
        var wallet = await wallets.FirstOrDefaultAsync(w => w.Id == request.WalletId);
        if (item is null || wallet is null) return Result.Failure(ErrorMessages.OrderFailedMoneyInWallet);

        var calc = new DiscountCalculationViewModel
        {
            PlanPrice = data.PlanPrice, DiscountAmount = data.DiscountAmount, DiscountId = data.DiscountId, DiscountType = data.DiscountType
        };
        // what the bank took plus the wallet share is the price that was quoted when the payment was opened
        var tax = new OrderTax(data.TaxPercent, data.TaxAmount);
        if (calc.FinalAmount + tax.Amount != request.OrderTotalAmount || request.Price + (request.WalletPaymentAmount ?? 0) != request.OrderTotalAmount) return Result.Failure(ErrorMessages.OrderFailedMoneyInWallet);

        var placed = await PlaceOrderAsync(request.UserId, item, calc, tax, wallet, request.WalletTransaction?.IP, request.Id);
        return placed.IsFailure ? Result.Failure(ErrorMessages.OrderFailedMoneyInWallet) : placed;
    }

    #endregion

    #region Core

    private async Task<decimal> TaxPercentAsync() =>
        (await settings.GetAllAsync(x => x.TaxPercent, x => x.Id == 1)).FirstOrDefault();

    private async Task<Result<(PlanItem Item, DiscountCalculationViewModel Calc, OrderTax Tax)>> PriceAsync(int userId, int planItemId, string? discountCode, bool withTax)
    {
        var item = await planItems.FirstOrDefaultAsync(x => x.Id == planItemId && !x.IsDeleted, null, default, "Plan");
        if (item is null || item.Plan.IsFree || item.Price <= 0)
            return Result.Failure<(PlanItem, DiscountCalculationViewModel, OrderTax)>("این طرح قابل خرید نیست.");

        var calc = await discounts.CalculateAsync(item.Id, userId, discountCode);
        // a wrong code is refused before any money moves
        if (calc.IsFailure) return Result.Failure<(PlanItem, DiscountCalculationViewModel, OrderTax)>(calc.Message!);
        // the percent is read here, never taken from the browser
        var percent = withTax ? await TaxPercentAsync() : 0;
        return Result.Success((item, calc.Value, new OrderTax(percent, Vat.Of(calc.Value.FinalAmount, percent))));
    }

    /// <summary>
    /// Takes the price out of the wallet, then writes the order, the wallet row and the user's plan: all or nothing,
    /// one purchase at a time per buyer.
    /// </summary>
    private async Task<Result> PlaceOrderAsync(int userId, PlanItem item, DiscountCalculationViewModel calc, OrderTax tax, Wallet wallet, string? ip, Guid? paymentRequestId)
    {
        var placed = await orders.RunExclusiveAsync($"plan-user-{userId}",
            () => WriteOrderAsync(userId, item, calc, tax, wallet, ip, paymentRequestId), r => r.IsSuccess);
        if (placed.IsFailure) return Result.Failure(placed.Message!);

        var order = placed.Value;
        await adminNotifications.PurchaseCompletedAsync(order);
        await notifications.CreateAsync(userId, Domain.Enums.Meeting.NotificationType.System, "طرح شما فعال شد",
            item.Plan.Product == PlanProduct.Webinar
                ? $"{item.Plan.Title} آماده است؛ هنگام ساخت وبینار آن را انتخاب کنید."
                : $"{item.Plan.Title} ({order.LengthTitle}) تا {(order.ExpireDate is { } end ? end.ToShamsi() : "بدون محدودیت زمانی")} فعال است.", "/Userpanel/Subscription/Orders");

        // VAT paid at checkout means the buyer ticked "official invoice": the request is filed with the purchase (it costs nothing more)
        if (tax.Amount > 0) await FileOfficialInvoiceAsync(order, ip);
        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    /// <summary>The purchase stands even when this fails; the buyer can still ask from the orders list.</summary>
    private async Task FileOfficialInvoiceAsync(OrderEntity order, string? ip)
    {
        try
        {
            var filed = await officialInvoices.PayWithWalletAsync(order.UserId, order.Id, ip);
            if (filed.IsFailure) logger.LogWarning("Official invoice of order {Order} was not filed: {Reason}", order.TrackingCode, filed.Message);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            logger.LogError(e, "Official invoice of order {Order} was not filed", order.TrackingCode);
        }
    }

    private async Task<Result<OrderEntity>> WriteOrderAsync(int userId, PlanItem item, DiscountCalculationViewModel calc, OrderTax tax, Wallet wallet, string? ip, Guid? paymentRequestId)
    {
        var price = calc.FinalAmount + tax.Amount;

        // a second click on "buy" must not buy (and charge) the same thing again
        var justNow = DateTime.Now.AddSeconds(-10);
        if (paymentRequestId is null && await orders.AnyAsync(x => x.UserId == userId && x.PlanItemId == item.Id && x.CreatedDate > justNow))
            return Result.Failure<OrderEntity>("این خرید همین حالا ثبت شد؛ سفارش‌های خود را ببینید.");

        if (price > 0 && !await wallets.TryDebitAsync(wallet.Id, price))
            return Result.Failure<OrderEntity>("موجودی کیف پول کافی نیست.");

        // the last use of a code goes to whoever takes it first; the rollback returns this buyer's money
        if (calc.DiscountId is { } discountId && !await discounts.TryConsumeUsageAsync(discountId))
            return Result.Failure<OrderEntity>("ظرفیت استفاده از این کد تخفیف تمام شده است.");

        var now = DateTime.Now;
        var plan = await StartPlanAsync(userId, item, now);

        var order = new OrderEntity
        {
            UserId = userId, PlanItemId = item.Id, TrackingCode = ShortLinkGenerators.GenerateBuyPlanTrackingCode(),
            PlanTitle = item.Plan.Title, LengthTitle = item.PlanLength.GetEnumName(), PlanPrice = calc.PlanPrice,
            DiscountAmount = calc.DiscountAmount, TaxPercent = tax.Percent, TaxAmount = tax.Amount, FinalAmount = price, DiscountType = calc.DiscountType, DiscountCodeId = calc.DiscountId,
            StartDate = plan.StartDate, ExpireDate = plan.EndDate, UserPlan = plan
        };
        await orders.InsertAsync(order);

        if (price > 0)
        {
            var after = await wallets.GetBalanceAsync(wallet.Id);
            await walletTransactions.InsertAsync(new WalletTransaction
            {
                WalletId = wallet.Id, UserId = userId, Order = order, Type = WalletTransactionType.Withdrawal,
                Status = WalletTransactionStatus.Successful, Price = price, BalanceBefore = after + price, BalanceAfter = after,
                TrackingCode = ShortLinkGenerators.GenerateBuyPlanTrackingCode(), IP = ip, Description = $"خرید {item.Plan.Title} ({order.LengthTitle})"
            });
        }

        if (paymentRequestId is { } id)
        {
            var request = await paymentRequests.FirstOrDefaultAsync(x => x.Id == id);
            if (request is not null) request.Order = order;
        }

        await orders.SaveChangesAsync();
        return Result.Success(order);
    }

    /// <summary>The same plan item again extends it from where it ends; a different one replaces the current plan from now (no proration).</summary>
    private async Task<UserPlan> StartPlanAsync(int userId, PlanItem item, DateTime now)
    {
        // a webinar pass is one webinar: it sits beside the subscription, never expires unused and replaces nothing
        if (item.Plan.Product == PlanProduct.Webinar)
        {
            var pass = new UserPlan { UserId = userId, PlanItemId = item.Id, StartDate = now };
            await userPlans.InsertAsync(pass);
            return pass;
        }

        var start = now;
        var active = await userPlans.GetAllAsync(x => x.UserId == userId && !x.IsDeleted && x.StartDate <= now && (x.EndDate == null || x.EndDate > now)
                                                      && x.PlanItem.Plan.Product != PlanProduct.Webinar);
        foreach (var a in active)
        {
            if (a.PlanItemId == item.Id && a.EndDate is { } end) { if (end > start) start = end; }
            else a.EndDate = now;
        }
        userPlans.UpdateRange(active);

        var plan = new UserPlan { UserId = userId, PlanItemId = item.Id, StartDate = start, EndDate = EndOf(start, item.PlanLength) };
        await userPlans.InsertAsync(plan);
        return plan;
    }

    private static DateTime? EndOf(DateTime start, PlanLength length) => length switch
    {
        PlanLength.OneDay => start.AddDays(1),
        PlanLength.OneMonth => start.AddMonths(1),
        PlanLength.ThreeMonth => start.AddMonths(3),
        PlanLength.SixMonth => start.AddMonths(6),
        PlanLength.OneYear => start.AddYears(1),
        _ => null
    };

    private static ClientOrderViewModel ToClient(OrderEntity o) => new()
    {
        Id = o.Id, TrackingCode = o.TrackingCode, PlanTitle = o.PlanTitle, LengthTitle = o.LengthTitle, PlanPrice = o.PlanPrice,
        DiscountAmount = o.DiscountAmount, TaxPercent = o.TaxPercent, TaxAmount = o.TaxAmount, FinalAmount = o.FinalAmount, CreatedDate = o.CreatedDate, StartDate = o.StartDate, ExpireDate = o.ExpireDate
    };

    private sealed record OrderPaymentData(int PlanItemId, decimal PlanPrice, decimal DiscountAmount, int? DiscountId, DiscountType DiscountType, decimal TaxPercent = 0, decimal TaxAmount = 0);

    private sealed record OrderTax(decimal Percent, decimal Amount);

    #endregion
}
