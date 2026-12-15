using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Finance;

#region Choices

public enum FinanceReportType
{
    [Display(Name = "نمای کلی")] Overview,
    [Display(Name = "درآمد و عملکرد")] Revenue,
    [Display(Name = "پرداخت‌ها")] Payments,
    [Display(Name = "سفارش‌ها و فروش")] Orders,
    [Display(Name = "موجودی کیف پول‌ها")] Wallets,
    [Display(Name = "تراکنش‌های کیف پول")] WalletTransactions,
    [Display(Name = "اصلاحات دستی")] Adjustments,
    [Display(Name = "تخفیف‌ها")] Discounts,
    [Display(Name = "حسابرسی و مغایرت‌گیری")] Audit
}

public enum FinanceSort
{
    [Display(Name = "جدیدترین")] Newest,
    [Display(Name = "قدیمی‌ترین")] Oldest,
    [Display(Name = "بیشترین مبلغ")] AmountDescending,
    [Display(Name = "کمترین مبلغ")] AmountAscending
}

public enum FinanceGroupBy
{
    [Display(Name = "روزانه")] Day,
    [Display(Name = "هفتگی")] Week,
    [Display(Name = "ماهانه")] Month,
    [Display(Name = "سالانه")] Year
}

public enum FinancePaymentStatus
{
    [Display(Name = "موفق")] Successful,
    [Display(Name = "در انتظار")] Pending,
    [Display(Name = "رهاشده (مهلت تمام شده)")] Expired,
    [Display(Name = "ناموفق (ثبت دستی)")] Failed,
    [Display(Name = "نیازمند بررسی")] Inconsistent
}

public enum FinanceWalletCategory
{
    [Display(Name = "شارژ کیف پول از درگاه")] TopUp,
    [Display(Name = "واریز درگاه برای خرید (عبوری)")] OrderGatewayDeposit,
    [Display(Name = "واریز دستی مدیر")] ManualCredit,
    [Display(Name = "واریز بدون منبع")] UnlinkedDeposit,
    [Display(Name = "برداشت بابت سفارش")] Purchase,
    [Display(Name = "برداشت دستی مدیر")] ManualDebit,
    [Display(Name = "برداشت بدون سفارش")] OtherWithdrawal,
    [Display(Name = "واریز درگاه برای فاکتور رسمی (عبوری)")] OfficialInvoiceGatewayDeposit,
    [Display(Name = "برداشت بابت فاکتور رسمی")] OfficialInvoicePayment
}

public enum FinanceCheck
{
    [Display(Name = "پرداخت موفق سفارش بدون سفارش ثبت‌شده")] PaidWithoutOrder,
    [Display(Name = "مغایرت قیمت، تخفیف و مبلغ نهایی سفارش")] OrderAmountMismatch,
    [Display(Name = "مغایرت برداشت کیف پول با مبلغ سفارش")] OrderWithdrawalMismatch,
    [Display(Name = "چند برداشت برای یک سفارش")] DuplicateWithdrawal,
    [Display(Name = "کد مرجع تکراری درگاه")] DuplicateRefId,
    [Display(Name = "واریز موفق بدون منبع")] UnlinkedDeposit,
    [Display(Name = "مغایرت موجودی کیف پول با گردش آن")] WalletBalanceMismatch,
    [Display(Name = "تراکنش در انتظار با مهلت تمام‌شده")] StalePending,
    [Display(Name = "تغییر وضعیت دستی توسط مدیر")] AdminStatusChange
}

#endregion

public class FinanceFilterViewModel
{
    /// <summary>Persian dates, yyyy/MM/dd</summary>
    public string? From { get; set; }
    public string? To { get; set; }
    public string? CompareFrom { get; set; }
    public string? CompareTo { get; set; }
    public string? Search { get; set; }
    public short? GatewayId { get; set; }
    public int? UserId { get; set; }
    public FinancePaymentStatus? Status { get; set; }
    public int? PaymentType { get; set; }
    public int? DiscountType { get; set; }
    public FinanceWalletCategory? Category { get; set; }
    public int? TransactionStatus { get; set; }
    public FinanceCheck? Check { get; set; }
    public FinanceSort Sort { get; set; }
    public FinanceGroupBy GroupBy { get; set; } = FinanceGroupBy.Month;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

/// <summary>A filter after its dates were read: the range is [From, To) and Now is fixed for the whole report.</summary>
public record FinanceQuery(FinanceFilterViewModel Filter, DateTime? From, DateTime? To, DateTime Now);

#region Report shape

public record ChartSeries(string Name, IReadOnlyList<decimal> Data);

public record ChartData(IReadOnlyList<string> Labels, IReadOnlyList<ChartSeries> Series, IReadOnlyList<string>? Titles = null);

public record FinanceCard(string Title, string Value, string Color, string? Hint = null, string? Url = null);
public record FinanceLink(string Controller, string Action, string Id);
public record FinanceRow(object?[] Cells, FinanceLink? Link = null);
public record FinanceTable(string Title, string[] Columns, List<FinanceRow> Rows);
public record FinanceChart(string Id, string Title, string Type, ChartData Data);

public class FinanceReportViewModel
{
    public FinanceReportType Type { get; set; }
    public FinanceFilterViewModel Filter { get; set; } = new();
    public string PeriodTitle { get; set; } = "";
    public string? Error { get; set; }
    public List<FinanceCard> Cards { get; } = [];
    public List<FinanceChart> Charts { get; } = [];
    public List<string> Notes { get; } = [];
    public List<string> Missing { get; } = [];
    public List<FinanceTable> Sections { get; } = [];
    public FinanceTable? List { get; set; }
    public int TotalRows { get; set; }
    public PagingViewModel? Paging { get; set; }
    public Dictionary<short, string> Gateways { get; set; } = [];
}

public class FinanceDetailViewModel
{
    public required string Title { get; set; }
    public List<(string Label, object? Value)> Fields { get; } = [];
    public List<FinanceLink> Links { get; } = [];
    public List<FinanceTable> Sections { get; } = [];
    public List<(string Title, string Text)> RawData { get; } = [];
}

#endregion

public static class FinanceRules
{
    /// <summary>The money story of one wallet row: where a deposit came from, what a withdrawal paid for.</summary>
    public static FinanceWalletCategory Categorize(int type, bool isManual, bool hasOrder, int? paymentType, int? walletCase = null)
    {
        var deposit = type == (int)WalletTransactionType.Deposit;
        if (isManual) return deposit ? FinanceWalletCategory.ManualCredit : FinanceWalletCategory.ManualDebit;
        if (!deposit)
            return hasOrder ? FinanceWalletCategory.Purchase
                : walletCase == (int)WalletTransactionCase.OfficialInvoice ? FinanceWalletCategory.OfficialInvoicePayment
                : FinanceWalletCategory.OtherWithdrawal;
        return paymentType switch
        {
            (int)PaymentRequestType.Wallet => FinanceWalletCategory.TopUp,
            (int)PaymentRequestType.Order => FinanceWalletCategory.OrderGatewayDeposit,
            (int)PaymentRequestType.OfficialInvoice => FinanceWalletCategory.OfficialInvoiceGatewayDeposit,
            _ => FinanceWalletCategory.UnlinkedDeposit
        };
    }

    public static FinancePaymentStatus Status(bool payed, int transactionStatus, DateTime? expireTime, DateTime now)
    {
        if (payed) return FinancePaymentStatus.Successful;
        return (WalletTransactionStatus)transactionStatus switch
        {
            WalletTransactionStatus.Failed => FinancePaymentStatus.Failed,
            WalletTransactionStatus.Successful => FinancePaymentStatus.Inconsistent,
            _ => expireTime <= now ? FinancePaymentStatus.Expired : FinancePaymentStatus.Pending
        };
    }
}

#region Query rows

public record FinancePage<T>(List<T> Items, int Total);
public record SalesTotals(int Count, decimal Gross, decimal Discount, decimal Net);
public record SalesDay(DateTime Day, int Count, decimal Gross, decimal Discount, decimal Net);
public record PlanSalesRow(string Plan, string Length, SalesTotals Totals);
public record GatewayRevenueRow(string Gateway, int Count, decimal Amount);
public record CustomerRow(int UserId, string Name, int Orders, decimal Net, DateTime LastOrder);
public record CustomerSummary(int Customers, int RepeatCustomers, List<CustomerRow> Top);
public record DiscountCodeRow(int? DiscountId, string? Title, string? Code, int Type, SalesTotals Totals);
public record PaymentStatusRow(FinancePaymentStatus Status, string? Gateway, int Count, decimal Amount);
public record GatewayConversion(int Attempts, int Paid, int Completed);
public record WalletCategoryRow(FinanceWalletCategory Category, int Count, decimal Amount);
public record WalletTotals(int Wallets, decimal Balance);
/// <summary>VAT collected: at checkout with the orders, and later for official invoices.</summary>
public record TaxTotals(decimal OrderTax, int Invoices, decimal InvoiceFees);

public class PaymentListRow
{
    public Guid Id { get; set; }
    public DateTime Date { get; set; }
    public string TrackingCode { get; set; } = "";
    public string? RefId { get; set; }
    public string Owner { get; set; } = "";
    public int Type { get; set; }
    public string? Gateway { get; set; }
    public decimal Amount { get; set; }
    public bool Payed { get; set; }
    public int TransactionStatus { get; set; }
    public DateTime? ExpireTime { get; set; }
    public int? OrderId { get; set; }
}

public class OrderListRow
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string TrackingCode { get; set; } = "";
    public string Owner { get; set; } = "";
    public string Plan { get; set; } = "";
    public string Length { get; set; } = "";
    public decimal Gross { get; set; }
    public decimal Discount { get; set; }
    public decimal Net { get; set; }
    public int DiscountType { get; set; }
    public string? DiscountCode { get; set; }
}

public class WalletListRow
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Owner { get; set; } = "";
    public decimal Balance { get; set; }
    public decimal Deposits { get; set; }
    public decimal Withdrawals { get; set; }
}

public class WalletTransactionListRow
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string TrackingCode { get; set; } = "";
    public string Owner { get; set; } = "";
    public int Type { get; set; }
    public int Status { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public int? OrderId { get; set; }
    public int? AdminUserId { get; set; }
    public int? PaymentType { get; set; }
    public int? Case { get; set; }
    public string? Description { get; set; }
}

public class StatusChangeRow
{
    public DateTime Date { get; set; }
    public int TransactionId { get; set; }
    public string TrackingCode { get; set; } = "";
    public string Admin { get; set; } = "";
    public int OldStatus { get; set; }
    public int NewStatus { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public string Description { get; set; } = "";
}

/// <summary>One thing the audit found that does not add up.</summary>
public class FinanceIssue
{
    public DateTime Date { get; set; }
    public string Reference { get; set; } = "";
    public string Owner { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal? Expected { get; set; }
    public string Controller { get; set; } = "Finance";
    public string Action { get; set; } = "";
    public string Id { get; set; } = "";
}

#endregion
