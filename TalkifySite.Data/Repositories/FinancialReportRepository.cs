using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Order;
using TalkifySite.Domain.Models.PaymentRequest;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.ViewModels.Finance;

namespace TalkifySite.Data.Repositories;

public class FinancialReportRepository(TalkifySiteDbContext context) : IFinancialReportRepository
{
    private IQueryable<Order> Orders => context.Orders.AsNoTracking().Where(x => !x.IsDeleted);
    private IQueryable<PaymentRequest> Payments => context.PaymentRequests.AsNoTracking().Where(x => !x.IsDeleted);
    private IQueryable<WalletTransaction> Transactions => context.WalletTransactions.AsNoTracking().Where(x => !x.IsDeleted);

    private static IQueryable<Order> InRange(IQueryable<Order> q, DateTime? from, DateTime? to) =>
        q.Where(x => (from == null || x.CreatedDate >= from) && (to == null || x.CreatedDate < to));

    private static IQueryable<PaymentRequest> InRange(IQueryable<PaymentRequest> q, DateTime? from, DateTime? to) =>
        q.Where(x => (from == null || x.CreatedDate >= from) && (to == null || x.CreatedDate < to));

    private static IQueryable<WalletTransaction> InRange(IQueryable<WalletTransaction> q, DateTime? from, DateTime? to) =>
        q.Where(x => (from == null || x.CreatedDate >= from) && (to == null || x.CreatedDate < to));

    private static IQueryable<WalletTransactionAudit> InRange(IQueryable<WalletTransactionAudit> q, DateTime? from, DateTime? to) =>
        q.Where(x => (from == null || x.CreatedDate >= from) && (to == null || x.CreatedDate < to));

    private static string Name(Domain.Models.User.User u) =>
        string.IsNullOrWhiteSpace(u.FirstName + u.LastName) ? u.Mobile : (u.FirstName + " " + u.LastName).Trim();

    #region Totals

    public async Task<Dictionary<short, string>> GetGatewaysAsync(CancellationToken ct = default) =>
        await context.PaymentGateway.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Title, ct);

    public async Task<SalesTotals> GetSalesTotalsAsync(DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var rows = await InRange(Orders, from, to)
            .GroupBy(_ => 1)
            .Select(g => new { Count = g.Count(), Gross = g.Sum(x => x.PlanPrice), Discount = g.Sum(x => x.DiscountAmount), Net = g.Sum(x => x.FinalAmount) })
            .ToListAsync(ct);
        var r = rows.FirstOrDefault();
        return r is null ? new SalesTotals(0, 0, 0, 0) : new SalesTotals(r.Count, r.Gross, r.Discount, r.Net);
    }

    public async Task<TaxTotals> GetTaxTotalsAsync(DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var orderTax = await InRange(Orders, from, to).SumAsync(x => (decimal?)x.TaxAmount, ct) ?? 0;
        var fees = await context.OfficialInvoices.AsNoTracking()
            .Where(x => !x.IsDeleted && x.Amount > 0 && (from == null || x.CreatedDate >= from) && (to == null || x.CreatedDate < to))
            .GroupBy(_ => 1).Select(g => new { Count = g.Count(), Amount = g.Sum(x => x.Amount) }).ToListAsync(ct);
        return new TaxTotals(orderTax, fees.FirstOrDefault()?.Count ?? 0, fees.FirstOrDefault()?.Amount ?? 0);
    }

    public async Task<List<SalesDay>> GetDailySalesAsync(DateTime? from, DateTime? to, CancellationToken ct = default) =>
        (await InRange(Orders, from, to)
            .GroupBy(x => x.CreatedDate.Date)
            .Select(g => new { Day = g.Key, Count = g.Count(), Gross = g.Sum(x => x.PlanPrice), Discount = g.Sum(x => x.DiscountAmount), Net = g.Sum(x => x.FinalAmount) })
            .OrderBy(x => x.Day).ToListAsync(ct))
        .Select(x => new SalesDay(x.Day, x.Count, x.Gross, x.Discount, x.Net)).ToList();

    public async Task<List<PlanSalesRow>> GetPlanSalesAsync(DateTime? from, DateTime? to, CancellationToken ct = default) =>
        (await InRange(Orders, from, to)
            .GroupBy(x => new { x.PlanTitle, x.LengthTitle })
            .Select(g => new { g.Key.PlanTitle, g.Key.LengthTitle, Count = g.Count(), Gross = g.Sum(x => x.PlanPrice), Discount = g.Sum(x => x.DiscountAmount), Net = g.Sum(x => x.FinalAmount) })
            .OrderByDescending(x => x.Net).ToListAsync(ct))
        .Select(x => new PlanSalesRow(x.PlanTitle, x.LengthTitle, new SalesTotals(x.Count, x.Gross, x.Discount, x.Net))).ToList();

    public async Task<List<GatewayRevenueRow>> GetGatewayRevenueAsync(DateTime? from, DateTime? to, CancellationToken ct = default) =>
        (await InRange(Payments, from, to).Where(x => x.Payed && x.GatewayId != null)
            .GroupBy(x => x.Gateway.Title)
            .Select(g => new { Gateway = g.Key, Count = g.Count(), Amount = g.Sum(x => x.Price) })
            .OrderByDescending(x => x.Amount).ToListAsync(ct))
        .Select(x => new GatewayRevenueRow(x.Gateway, x.Count, x.Amount)).ToList();

    public async Task<CustomerSummary> GetCustomersAsync(DateTime? from, DateTime? to, int top, CancellationToken ct = default)
    {
        var grouped = await InRange(Orders, from, to)
            .GroupBy(x => x.UserId)
            .Select(g => new { UserId = g.Key, Orders = g.Count(), Net = g.Sum(x => x.FinalAmount), Last = g.Max(x => x.CreatedDate) })
            .ToListAsync(ct);
        var best = grouped.OrderByDescending(x => x.Net).Take(top).ToList();
        var ids = best.Select(x => x.UserId).ToList();
        var users = await context.Users.AsNoTracking().Where(u => ids.Contains(u.Id)).ToListAsync(ct);
        var rows = best.Select(x => new CustomerRow(x.UserId, Name(users.First(u => u.Id == x.UserId)), x.Orders, x.Net, x.Last)).ToList();
        return new CustomerSummary(grouped.Count, grouped.Count(x => x.Orders > 1), rows);
    }

    public async Task<List<DiscountCodeRow>> GetDiscountSalesAsync(DateTime? from, DateTime? to, CancellationToken ct = default) =>
        (await InRange(Orders, from, to).Where(x => x.DiscountAmount > 0)
            .GroupBy(x => new { x.DiscountCodeId, x.DiscountType })
            .Select(g => new
            {
                g.Key.DiscountCodeId, Type = (int)g.Key.DiscountType, Title = g.Max(x => x.DiscountCode!.Title), Code = g.Max(x => x.DiscountCode!.Code),
                Count = g.Count(), Gross = g.Sum(x => x.PlanPrice), Discount = g.Sum(x => x.DiscountAmount), Net = g.Sum(x => x.FinalAmount)
            })
            .OrderByDescending(x => x.Discount).ToListAsync(ct))
        .Select(x => new DiscountCodeRow(x.DiscountCodeId, x.Title, x.Code, x.Type, new SalesTotals(x.Count, x.Gross, x.Discount, x.Net))).ToList();

    #endregion

    #region Payments and wallets

    private IQueryable<PaymentRequest> PaymentsOf(FinanceQuery q)
    {
        var f = q.Filter;
        var query = InRange(Payments, q.From, q.To);
        if (f.UserId is not null) query = query.Where(x => x.UserId == f.UserId);
        if (f.GatewayId is not null) query = query.Where(x => x.GatewayId == f.GatewayId);
        if (f.PaymentType is not null) query = query.Where(x => (int)x.Type == f.PaymentType);
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var s = $"%{f.Search.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.WalletTransaction.TrackingCode, s) || EF.Functions.Like(x.RefId ?? "", s)
                || EF.Functions.Like(x.User.Mobile, s) || EF.Functions.Like(x.User.FirstName + " " + x.User.LastName, s));
        }
        if (f.Status is { } status)
        {
            var now = q.Now;
            query = status switch
            {
                FinancePaymentStatus.Successful => query.Where(x => x.Payed),
                FinancePaymentStatus.Failed => query.Where(x => !x.Payed && x.WalletTransaction.Status == WalletTransactionStatus.Failed),
                FinancePaymentStatus.Inconsistent => query.Where(x => !x.Payed && x.WalletTransaction.Status == WalletTransactionStatus.Successful),
                FinancePaymentStatus.Expired => query.Where(x => !x.Payed && x.WalletTransaction.Status == WalletTransactionStatus.Pending && x.WalletTransaction.ExpireTime <= now),
                _ => query.Where(x => !x.Payed && x.WalletTransaction.Status == WalletTransactionStatus.Pending && (x.WalletTransaction.ExpireTime == null || x.WalletTransaction.ExpireTime > now))
            };
        }
        return query;
    }

    public async Task<List<PaymentStatusRow>> GetPaymentSummaryAsync(FinanceQuery q, CancellationToken ct = default)
    {
        var rows = await PaymentsOf(q)
            .Select(x => new { x.Payed, Status = (int)x.WalletTransaction.Status, x.WalletTransaction.ExpireTime, Gateway = x.Gateway.Title, x.Price })
            .ToListAsync(ct);
        return rows.GroupBy(x => (FinanceRules.Status(x.Payed, x.Status, x.ExpireTime, q.Now), x.Gateway))
            .Select(g => new PaymentStatusRow(g.Key.Item1, g.Key.Gateway, g.Count(), g.Sum(x => x.Price))).ToList();
    }

    public async Task<GatewayConversion> GetOrderConversionAsync(DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var rows = await InRange(Payments, from, to).Where(x => x.Type == PaymentRequestType.Order)
            .Select(x => new { x.Payed, Done = x.OrderId != null }).ToListAsync(ct);
        return new GatewayConversion(rows.Count, rows.Count(x => x.Payed), rows.Count(x => x.Done));
    }

    public async Task<List<WalletCategoryRow>> GetWalletFlowsAsync(DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var rows = await InRange(Transactions, from, to).Where(x => x.Status == WalletTransactionStatus.Successful)
            .Select(x => new { Type = (int)x.Type, Manual = x.AdminUserId != null, HasOrder = x.OrderId != null, PaymentType = x.PaymentRequest == null ? (int?)null : (int)x.PaymentRequest.Type, Case = (int?)x.Case, x.Price })
            .ToListAsync(ct);
        return rows.GroupBy(x => FinanceRules.Categorize(x.Type, x.Manual, x.HasOrder, x.PaymentType, x.Case))
            .Select(g => new WalletCategoryRow(g.Key, g.Count(), g.Sum(x => x.Price))).ToList();
    }

    public async Task<WalletTotals> GetWalletTotalsAsync(CancellationToken ct = default)
    {
        var r = await context.Wallets.AsNoTracking().Where(x => !x.IsDeleted).GroupBy(_ => 1)
            .Select(g => new { Count = g.Count(), Balance = g.Sum(x => x.Balance) }).ToListAsync(ct);
        return r.Count == 0 ? new WalletTotals(0, 0) : new WalletTotals(r[0].Count, r[0].Balance);
    }

    public async Task<FinancePage<PaymentListRow>> GetPaymentsAsync(FinanceQuery q, int skip, int take, CancellationToken ct = default)
    {
        var query = PaymentsOf(q);
        query = q.Filter.Sort switch
        {
            FinanceSort.Oldest => query.OrderBy(x => x.CreatedDate),
            FinanceSort.AmountDescending => query.OrderByDescending(x => x.Price),
            FinanceSort.AmountAscending => query.OrderBy(x => x.Price),
            _ => query.OrderByDescending(x => x.CreatedDate)
        };
        var total = await query.CountAsync(ct);
        var rows = await query.Skip(skip).Take(take).Select(x => new
        {
            x.Id, Date = x.CreatedDate, x.WalletTransaction.TrackingCode, x.RefId, User = x.User, Type = (int)x.Type,
            Gateway = x.Gateway == null ? null : x.Gateway.Title, Amount = x.Price, x.Payed, Status = (int)x.WalletTransaction.Status, x.WalletTransaction.ExpireTime, x.OrderId
        }).ToListAsync(ct);
        return new(rows.Select(x => new PaymentListRow
        {
            Id = x.Id, Date = x.Date, TrackingCode = x.TrackingCode, RefId = x.RefId, Owner = Name(x.User), Type = x.Type, Gateway = x.Gateway,
            Amount = x.Amount, Payed = x.Payed, TransactionStatus = x.Status, ExpireTime = x.ExpireTime, OrderId = x.OrderId
        }).ToList(), total);
    }

    private IQueryable<Order> OrdersOf(FinanceQuery q, bool onlyDiscounted)
    {
        var f = q.Filter;
        var query = InRange(Orders, q.From, q.To);
        if (f.UserId is not null) query = query.Where(x => x.UserId == f.UserId);
        if (f.DiscountType is not null) query = query.Where(x => (int)x.DiscountType == f.DiscountType);
        if (onlyDiscounted) query = query.Where(x => x.DiscountAmount > 0);
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var s = $"%{f.Search.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.TrackingCode, s) || EF.Functions.Like(x.User.Mobile, s)
                || EF.Functions.Like(x.User.FirstName + " " + x.User.LastName, s) || EF.Functions.Like(x.PlanTitle, s));
        }
        return query;
    }

    public async Task<FinancePage<OrderListRow>> GetOrdersAsync(FinanceQuery q, bool onlyDiscounted, int skip, int take, CancellationToken ct = default)
    {
        var query = OrdersOf(q, onlyDiscounted);
        query = q.Filter.Sort switch
        {
            FinanceSort.Oldest => query.OrderBy(x => x.CreatedDate),
            FinanceSort.AmountDescending => query.OrderByDescending(x => x.FinalAmount),
            FinanceSort.AmountAscending => query.OrderBy(x => x.FinalAmount),
            _ => query.OrderByDescending(x => x.CreatedDate)
        };
        var total = await query.CountAsync(ct);
        var rows = await query.Skip(skip).Take(take).Select(x => new { x.Id, Date = x.CreatedDate, x.TrackingCode, x.User, x.PlanTitle, x.LengthTitle, x.PlanPrice, x.DiscountAmount, x.FinalAmount, Type = (int)x.DiscountType, Code = x.DiscountCode == null ? null : x.DiscountCode.Code }).ToListAsync(ct);
        return new(rows.Select(x => new OrderListRow
        {
            Id = x.Id, Date = x.Date, TrackingCode = x.TrackingCode, Owner = Name(x.User), Plan = x.PlanTitle, Length = x.LengthTitle,
            Gross = x.PlanPrice, Discount = x.DiscountAmount, Net = x.FinalAmount, DiscountType = x.Type, DiscountCode = x.Code
        }).ToList(), total);
    }

    public async Task<FinancePage<WalletListRow>> GetWalletsAsync(FinanceQuery q, int skip, int take, CancellationToken ct = default)
    {
        var f = q.Filter;
        var query = context.Wallets.AsNoTracking().Where(x => !x.IsDeleted);
        if (f.UserId is not null) query = query.Where(x => x.UserId == f.UserId);
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var s = $"%{f.Search.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.User.Mobile, s) || EF.Functions.Like(x.User.FirstName + " " + x.User.LastName, s));
        }
        query = f.Sort == FinanceSort.AmountAscending ? query.OrderBy(x => x.Balance) : query.OrderByDescending(x => x.Balance);
        var total = await query.CountAsync(ct);
        var rows = await query.Skip(skip).Take(take).Select(x => new
        {
            x.Id, x.UserId, x.User, x.Balance,
            Deposits = context.WalletTransactions.Where(t => t.WalletId == x.Id && t.Status == WalletTransactionStatus.Successful && t.Type == WalletTransactionType.Deposit).Sum(t => (decimal?)t.Price) ?? 0,
            Withdrawals = context.WalletTransactions.Where(t => t.WalletId == x.Id && t.Status == WalletTransactionStatus.Successful && t.Type == WalletTransactionType.Withdrawal).Sum(t => (decimal?)t.Price) ?? 0
        }).ToListAsync(ct);
        return new(rows.Select(x => new WalletListRow { Id = x.Id, UserId = x.UserId, Owner = Name(x.User), Balance = x.Balance, Deposits = x.Deposits, Withdrawals = x.Withdrawals }).ToList(), total);
    }

    public async Task<FinancePage<WalletTransactionListRow>> GetWalletTransactionsAsync(FinanceQuery q, bool manualOnly, int skip, int take, CancellationToken ct = default)
    {
        var f = q.Filter;
        var query = InRange(Transactions, q.From, q.To);
        if (manualOnly) query = query.Where(x => x.AdminUserId != null);
        if (f.UserId is not null) query = query.Where(x => x.UserId == f.UserId);
        if (f.TransactionStatus is not null) query = query.Where(x => (int)x.Status == f.TransactionStatus);
        if (f.Category is { } category)
            query = category switch
            {
                FinanceWalletCategory.ManualCredit => query.Where(x => x.AdminUserId != null && x.Type == WalletTransactionType.Deposit),
                FinanceWalletCategory.ManualDebit => query.Where(x => x.AdminUserId != null && x.Type == WalletTransactionType.Withdrawal),
                FinanceWalletCategory.Purchase => query.Where(x => x.AdminUserId == null && x.Type == WalletTransactionType.Withdrawal && x.OrderId != null),
                FinanceWalletCategory.OtherWithdrawal => query.Where(x => x.AdminUserId == null && x.Type == WalletTransactionType.Withdrawal && x.OrderId == null && x.Case != WalletTransactionCase.OfficialInvoice),
                FinanceWalletCategory.OfficialInvoicePayment => query.Where(x => x.AdminUserId == null && x.Type == WalletTransactionType.Withdrawal && x.Case == WalletTransactionCase.OfficialInvoice),
                FinanceWalletCategory.OfficialInvoiceGatewayDeposit => query.Where(x => x.AdminUserId == null && x.Type == WalletTransactionType.Deposit && x.PaymentRequest != null && x.PaymentRequest.Type == PaymentRequestType.OfficialInvoice),
                FinanceWalletCategory.TopUp => query.Where(x => x.AdminUserId == null && x.Type == WalletTransactionType.Deposit && x.PaymentRequest != null && x.PaymentRequest.Type == PaymentRequestType.Wallet),
                FinanceWalletCategory.OrderGatewayDeposit => query.Where(x => x.AdminUserId == null && x.Type == WalletTransactionType.Deposit && x.PaymentRequest != null && x.PaymentRequest.Type == PaymentRequestType.Order),
                _ => query.Where(x => x.AdminUserId == null && x.Type == WalletTransactionType.Deposit && x.PaymentRequest == null)
            };
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var s = $"%{f.Search.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.TrackingCode, s) || EF.Functions.Like(x.User.Mobile, s) || EF.Functions.Like(x.User.FirstName + " " + x.User.LastName, s));
        }
        query = f.Sort switch
        {
            FinanceSort.Oldest => query.OrderBy(x => x.CreatedDate),
            FinanceSort.AmountDescending => query.OrderByDescending(x => x.Price),
            FinanceSort.AmountAscending => query.OrderBy(x => x.Price),
            _ => query.OrderByDescending(x => x.CreatedDate)
        };
        var total = await query.CountAsync(ct);
        var rows = await query.Skip(skip).Take(take).Select(x => new
        {
            x.Id, Date = x.CreatedDate, x.TrackingCode, x.User, Type = (int)x.Type, Status = (int)x.Status, Amount = x.Price, x.BalanceBefore, x.BalanceAfter,
            x.OrderId, x.AdminUserId, PaymentType = x.PaymentRequest == null ? (int?)null : (int)x.PaymentRequest.Type, Case = (int?)x.Case, x.Description
        }).ToListAsync(ct);
        return new(rows.Select(x => new WalletTransactionListRow
        {
            Id = x.Id, Date = x.Date, TrackingCode = x.TrackingCode, Owner = Name(x.User), Type = x.Type, Status = x.Status, Amount = x.Amount,
            BalanceBefore = x.BalanceBefore, BalanceAfter = x.BalanceAfter, OrderId = x.OrderId, AdminUserId = x.AdminUserId, PaymentType = x.PaymentType, Case = x.Case, Description = x.Description
        }).ToList(), total);
    }

    public async Task<FinancePage<StatusChangeRow>> GetStatusChangesAsync(FinanceQuery q, int skip, int take, CancellationToken ct = default)
    {
        var query = InRange(context.WalletTransactionAudits.AsNoTracking().Where(x => !x.IsDeleted), q.From, q.To);
        if (q.Filter.UserId is not null) query = query.Where(x => x.WalletTransaction.UserId == q.Filter.UserId);
        query = query.OrderByDescending(x => x.CreatedDate);
        var total = await query.CountAsync(ct);
        var rows = await query.Skip(skip).Take(take).Select(x => new
        {
            Date = x.CreatedDate, x.WalletTransactionId, x.WalletTransaction.TrackingCode, Admin = x.AdminUser, Old = (int)x.OldStatus, New = (int)x.NewStatus,
            Amount = x.WalletTransaction.Price, x.BalanceBefore, x.BalanceAfter, x.Description
        }).ToListAsync(ct);
        return new(rows.Select(x => new StatusChangeRow
        {
            Date = x.Date, TransactionId = x.WalletTransactionId, TrackingCode = x.TrackingCode, Admin = Name(x.Admin), OldStatus = x.Old, NewStatus = x.New,
            Amount = x.Amount, BalanceBefore = x.BalanceBefore, BalanceAfter = x.BalanceAfter, Description = x.Description
        }).ToList(), total);
    }

    #endregion

    #region Audit

    // each check is one query that flags rows; counting and listing share it
    private IQueryable<FinanceIssue>? IssuesOf(FinanceCheck check, FinanceQuery q)
    {
        var now = q.Now;
        switch (check)
        {
            case FinanceCheck.PaidWithoutOrder:
                return InRange(Payments, q.From, q.To).Where(x => x.Payed && x.Type != PaymentRequestType.Wallet && x.OrderId == null)
                    .Select(x => new FinanceIssue { Date = x.CreatedDate, Reference = x.WalletTransaction.TrackingCode, Owner = x.User.Mobile, Amount = x.Price, Action = "Payment", Id = x.Id.ToString() });
            case FinanceCheck.OrderAmountMismatch:
                return InRange(Orders, q.From, q.To).Where(x => x.PlanPrice - x.DiscountAmount + x.TaxAmount != x.FinalAmount && !(x.PlanPrice - x.DiscountAmount < 0 && x.FinalAmount == 0))
                    .Select(x => new FinanceIssue { Date = x.CreatedDate, Reference = x.TrackingCode, Owner = x.User.Mobile, Amount = x.FinalAmount, Expected = x.PlanPrice - x.DiscountAmount + x.TaxAmount, Controller = "Order", Action = "Detail", Id = x.Id.ToString() });
            case FinanceCheck.OrderWithdrawalMismatch:
                return InRange(Orders, q.From, q.To).Where(x => x.FinalAmount > 0 &&
                        (x.WalletTransactions.Where(t => !t.IsDeleted && t.Type == WalletTransactionType.Withdrawal && t.Status == WalletTransactionStatus.Successful).Sum(t => (decimal?)t.Price) ?? 0) != x.FinalAmount)
                    .Select(x => new FinanceIssue { Date = x.CreatedDate, Reference = x.TrackingCode, Owner = x.User.Mobile, Amount = x.WalletTransactions.Where(t => !t.IsDeleted && t.Type == WalletTransactionType.Withdrawal && t.Status == WalletTransactionStatus.Successful).Sum(t => (decimal?)t.Price) ?? 0, Expected = x.FinalAmount, Controller = "Order", Action = "Detail", Id = x.Id.ToString() });
            case FinanceCheck.DuplicateWithdrawal:
                return InRange(Orders, q.From, q.To).Where(x => x.WalletTransactions.Count(t => !t.IsDeleted && t.Type == WalletTransactionType.Withdrawal && t.Status == WalletTransactionStatus.Successful) > 1)
                    .Select(x => new FinanceIssue { Date = x.CreatedDate, Reference = x.TrackingCode, Owner = x.User.Mobile, Amount = x.FinalAmount, Controller = "Order", Action = "Detail", Id = x.Id.ToString() });
            case FinanceCheck.DuplicateRefId:
                return InRange(Payments, q.From, q.To).Where(x => x.Payed && x.RefId != null && Payments.Count(o => o.Payed && o.RefId == x.RefId && o.GatewayId == x.GatewayId) > 1)
                    .Select(x => new FinanceIssue { Date = x.CreatedDate, Reference = x.RefId!, Owner = x.User.Mobile, Amount = x.Price, Action = "Payment", Id = x.Id.ToString() });
            case FinanceCheck.UnlinkedDeposit:
                return InRange(Transactions, q.From, q.To).Where(x => x.Status == WalletTransactionStatus.Successful && x.Type == WalletTransactionType.Deposit && x.AdminUserId == null && x.PaymentRequest == null)
                    .Select(x => new FinanceIssue { Date = x.CreatedDate, Reference = x.TrackingCode, Owner = x.User.Mobile, Amount = x.Price, Action = "Transaction", Id = x.Id.ToString() });
            case FinanceCheck.StalePending:
                return InRange(Transactions, q.From, q.To).Where(x => x.Status == WalletTransactionStatus.Pending && x.ExpireTime <= now)
                    .Select(x => new FinanceIssue { Date = x.CreatedDate, Reference = x.TrackingCode, Owner = x.User.Mobile, Amount = x.Price, Action = "Transaction", Id = x.Id.ToString() });
            case FinanceCheck.AdminStatusChange:
                return InRange(context.WalletTransactionAudits.AsNoTracking().Where(x => !x.IsDeleted), q.From, q.To)
                    .Select(x => new FinanceIssue { Date = x.CreatedDate, Reference = x.WalletTransaction.TrackingCode, Owner = x.WalletTransaction.User.Mobile, Amount = x.WalletTransaction.Price, Action = "Transaction", Id = x.WalletTransactionId.ToString() });
            default:
                return null; // WalletBalanceMismatch is computed in memory
        }
    }

    public async Task<Dictionary<FinanceCheck, int>> CountIssuesAsync(FinanceQuery q, CancellationToken ct = default)
    {
        var result = new Dictionary<FinanceCheck, int>();
        foreach (var check in Enum.GetValues<FinanceCheck>())
        {
            var query = IssuesOf(check, q);
            result[check] = query is null ? (await WalletMismatchesAsync(ct)).Count : await query.CountAsync(ct);
        }
        return result;
    }

    public async Task<FinancePage<FinanceIssue>> GetIssuesAsync(FinanceCheck check, FinanceQuery q, int skip, int take, CancellationToken ct = default)
    {
        var query = IssuesOf(check, q);
        if (query is null)
        {
            var all = await WalletMismatchesAsync(ct);
            return new(all.Skip(skip).Take(take).ToList(), all.Count);
        }
        var total = await query.CountAsync(ct);
        return new(await query.OrderByDescending(x => x.Date).Skip(skip).Take(take).ToListAsync(ct), total);
    }

    /// <summary>A wallet balance must equal deposits minus withdrawals of its successful rows.</summary>
    private async Task<List<FinanceIssue>> WalletMismatchesAsync(CancellationToken ct) =>
        (await context.Wallets.AsNoTracking().Where(x => !x.IsDeleted).Select(w => new
        {
            w.Id, w.User.Mobile, w.Balance, w.CreatedDate,
            Net = context.WalletTransactions.Where(t => t.WalletId == w.Id && t.Status == WalletTransactionStatus.Successful)
                .Sum(t => t.Type == WalletTransactionType.Deposit ? t.Price : -t.Price)
        }).ToListAsync(ct)).Where(x => x.Net != x.Balance)
        .Select(x => new FinanceIssue { Date = x.CreatedDate, Reference = $"کیف پول {x.Id}", Owner = x.Mobile, Amount = x.Balance, Expected = x.Net, Controller = "Finance", Action = "Wallets", Id = "" }).ToList();

    #endregion

    #region Detail

    public Task<PaymentRequest?> GetPaymentAsync(Guid id, CancellationToken ct = default) =>
        context.PaymentRequests.AsNoTracking().Include(x => x.User).Include(x => x.Gateway).Include(x => x.WalletTransaction)
            .Include(x => x.Order).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

    public Task<WalletTransaction?> GetTransactionAsync(int id, CancellationToken ct = default) =>
        context.WalletTransactions.AsNoTracking().Include(x => x.User).Include(x => x.AdminUser).Include(x => x.Order).Include(x => x.PaymentRequest)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

    #endregion
}
