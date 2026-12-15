using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Tools;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;
using TalkifySite.Domain.ViewModels.Finance;

namespace TalkifySite.Application.Services.Implementations;

/// <summary>All amounts are Toman, as stored.</summary>
public class FinancialReportService(IFinancialReportRepository repository) : IFinancialReportService
{
    private const int TopCustomers = 20;
    private const int AuditRowsShown = 100;
    private const int MaxChartPoints = 90;
    private static readonly int[] PageSizes = [25, 50, 100, 500];

    private const string NoFailures =
        "پرداخت ناموفق یا لغوشده: بازگشت ناموفق از درگاه ثبت نمی‌شود. پرداختِ انجام‌نشده فقط «در انتظار» یا " +
        "«رهاشده» است؛ «ناموفق» تنها وقتی دیده می‌شود که وضعیت تراکنش دستی تغییر کرده باشد.";

    #region Report

    public async Task<FinanceReportViewModel> GetAsync(FinanceReportType type, FinanceFilterViewModel filter, CancellationToken ct = default)
    {
        Normalize(filter);
        var model = new FinanceReportViewModel { Type = type, Filter = filter };

        if (BuildQuery(filter) is not { } query)
        {
            model.Error = "تاریخ واردشده معتبر نیست یا شروع بازه بعد از پایان آن است.";
            return model;
        }

        model.PeriodTitle = PeriodTitle(query.From, query.To);
        model.Gateways = await repository.GetGatewaysAsync(ct);
        await FillAsync(model, query, (filter.Page - 1) * filter.PageSize, ct);
        if (model.List is not null) model.Paging = Paging(filter, model.TotalRows);
        return model;
    }

    public async Task<Result<FinanceTable>> GetExportTableAsync(FinanceReportType type, FinanceFilterViewModel filter, int table, int maxRows, CancellationToken ct = default)
    {
        Normalize(filter);
        // exports are not paged: ask the list for everything up to the cap
        filter.Page = 1;
        filter.PageSize = maxRows;

        if (BuildQuery(filter) is not { } query) return Result.Failure<FinanceTable>("تاریخ واردشده معتبر نیست.");

        var model = new FinanceReportViewModel { Type = type, Filter = filter };
        await FillAsync(model, query, 0, ct);

        var result = table == -1 ? model.List : table >= 0 && table < model.Sections.Count ? model.Sections[table] : null;
        if (result is null) return Result.Failure<FinanceTable>(ErrorMessages.NotFoundError);

        // a cut file must never look complete
        if (table == -1 && model.TotalRows > result.Rows.Count)
        {
            var warning = new object?[result.Columns.Length];
            warning[0] = $"خروجی ناقص: {result.Rows.Count} ردیف از {model.TotalRows}. بازه یا فیلتر را محدودتر کنید.";
            result.Rows.Insert(0, new FinanceRow(warning));
        }
        return result;
    }

    private Task FillAsync(FinanceReportViewModel model, FinanceQuery query, int skip, CancellationToken ct) =>
        model.Type switch
        {
            FinanceReportType.Revenue => RevenueAsync(model, query, ct),
            FinanceReportType.Payments => PaymentsAsync(model, query, skip, ct),
            FinanceReportType.Orders => OrdersAsync(model, query, false, skip, ct),
            FinanceReportType.Wallets => WalletsAsync(model, query, skip, ct),
            FinanceReportType.WalletTransactions => WalletTransactionsAsync(model, query, false, skip, ct),
            FinanceReportType.Adjustments => AdjustmentsAsync(model, query, skip, ct),
            FinanceReportType.Discounts => DiscountsAsync(model, query, skip, ct),
            FinanceReportType.Audit => AuditAsync(model, query, skip, ct),
            _ => OverviewAsync(model, query, ct)
        };

    // query string values are user input
    private static void Normalize(FinanceFilterViewModel filter)
    {
        filter.Page = Math.Clamp(filter.Page, 1, 1_000_000);
        if (!PageSizes.Contains(filter.PageSize)) filter.PageSize = PageSizes[0];
        if (!Enum.IsDefined(filter.Sort)) filter.Sort = FinanceSort.Newest;
        if (!Enum.IsDefined(filter.GroupBy)) filter.GroupBy = FinanceGroupBy.Month;
        if (filter.Check is { } check && !Enum.IsDefined(check)) filter.Check = null;
        if (filter.Status is { } status && !Enum.IsDefined(status)) filter.Status = null;
        if (filter.Category is { } category && !Enum.IsDefined(category)) filter.Category = null;
    }

    private static FinanceQuery? BuildQuery(FinanceFilterViewModel filter) =>
        TryRange(filter.From, filter.To, out var from, out var to) ? new FinanceQuery(filter, from, to, DateTime.Now) : null;

    // [from, to) in whole days; an empty box leaves that end open
    private static bool TryRange(string? fromText, string? toText, out DateTime? from, out DateTime? to)
    {
        from = to = null;
        if (!string.IsNullOrWhiteSpace(fromText) && (from = DashboardCalendar.Parse(fromText)) is null) return false;
        if (!string.IsNullOrWhiteSpace(toText))
        {
            if (DashboardCalendar.Parse(toText) is not { } last) return false;
            to = last.AddDays(1);
        }
        return !(from >= to);
    }

    private static string PeriodTitle(DateTime? from, DateTime? to) => (from, to) switch
    {
        (null, null) => "کل دوره",
        ({ } f, null) => $"از {f.ToShamsi()}",
        (null, { } t) => $"تا {t.AddDays(-1).ToShamsi()}",
        ({ } f, { } t) => $"{f.ToShamsi()} تا {t.AddDays(-1).ToShamsi()}"
    };

    private static PagingViewModel Paging(FinanceFilterViewModel filter, int total)
    {
        var pages = (int)Math.Ceiling(total / (double)filter.PageSize);
        return new PagingViewModel { Page = filter.Page, StartPage = Math.Max(1, filter.Page - 4), EndPage = Math.Min(pages, filter.Page + 4) };
    }

    #endregion

    #region Overview

    private async Task AddTaxCardsAsync(FinanceReportViewModel model, FinanceQuery query, CancellationToken ct)
    {
        var tax = await repository.GetTaxTotalsAsync(query.From, query.To, ct);
        model.Cards.Add(new FinanceCard("دریافتی فاکتور رسمی", Money(tax.InvoiceFees), "info", $"{tax.Invoices:#,0} درخواست پولی"));
        model.Cards.Add(new FinanceCard("مالیات بر ارزش افزوده", Money(tax.OrderTax + tax.InvoiceFees), "warning", "سفارش‌ها و فاکتورهای رسمی"));
    }

    private async Task OverviewAsync(FinanceReportViewModel model, FinanceQuery query, CancellationToken ct)
    {
        // the overview is about the whole system: list filters do not apply
        var clean = query with { Filter = new FinanceFilterViewModel { From = query.Filter.From, To = query.Filter.To } };

        var sales = await repository.GetSalesTotalsAsync(query.From, query.To, ct);
        var payments = await repository.GetPaymentSummaryAsync(clean, ct);
        var flows = await repository.GetWalletFlowsAsync(query.From, query.To, ct);
        var wallets = await repository.GetWalletTotalsAsync(ct);
        var stuck = (await repository.CountIssuesAsync(clean, ct))[FinanceCheck.PaidWithoutOrder];

        model.Cards.Add(new FinanceCard("فروش ناخالص", Money(sales.Gross), "primary", "قیمت طرح‌ها پیش از تخفیف"));
        model.Cards.Add(new FinanceCard("تخفیف‌ها", Money(sales.Discount), "warning"));
        model.Cards.Add(new FinanceCard("درآمد خالص (کل درآمد)", Money(sales.Net), "success", $"{sales.Count:#,0} سفارش موفق"));
        await AddTaxCardsAsync(model, query, ct);

        foreach (var status in Enum.GetValues<FinancePaymentStatus>())
        {
            var rows = payments.Where(x => x.Status == status).ToList();
            if (status == FinancePaymentStatus.Inconsistent && rows.Count == 0) continue;
            model.Cards.Add(new FinanceCard($"پرداخت {status.GetEnumName()}", rows.Sum(x => x.Count).ToString("#,0"),
                status == FinancePaymentStatus.Successful ? "success" : status == FinancePaymentStatus.Pending ? "warning" : "danger",
                $"مبلغ: {Money(rows.Sum(x => x.Amount))} تومان"));
        }

        WalletCategoryRow Flow(FinanceWalletCategory category) => flows.FirstOrDefault(x => x.Category == category) ?? new WalletCategoryRow(category, 0, 0);

        model.Cards.Add(new FinanceCard("موجودی کل کیف پول‌ها (اکنون)", Money(wallets.Balance), "info", "بدهی شرکت: پول پیش‌پرداخت مشتریان"));
        model.Cards.Add(new FinanceCard("واریز به کیف پول (شارژ و دستی)", Money(Flow(FinanceWalletCategory.TopUp).Amount + Flow(FinanceWalletCategory.ManualCredit).Amount), "primary", "بدون واریزهای عبوری خرید"));
        model.Cards.Add(new FinanceCard("برداشت دستی از کیف پول", Money(Flow(FinanceWalletCategory.ManualDebit).Amount), "secondary", $"برداشت خرید: {Money(Flow(FinanceWalletCategory.Purchase).Amount)}"));
        model.Cards.Add(new FinanceCard("پرداخت‌شده بدون سفارش", stuck.ToString("#,0"), stuck > 0 ? "danger" : "success", "پول در کیف پول مشتری مانده است", $"/Admin/Finance/Audit?Check={FinanceCheck.PaidWithoutOrder}"));

        model.Sections.Add(new FinanceTable("گردش کیف پول (تراکنش‌های موفق)", ["نوع", "تعداد", "مبلغ"],
            flows.OrderBy(x => x.Category).Select(x => Row(x.Category.GetEnumName(), x.Count, x.Amount)).ToList()));

        var daily = await repository.GetDailySalesAsync(query.From, query.To, ct);
        model.Charts.Add(TrendChart("finance-trend", "روند درآمد خالص ماهانه (تومان)", Buckets(daily, FinanceGroupBy.Month, query.From, query.To)));

        var gateways = await repository.GetGatewayRevenueAsync(query.From, query.To, ct);
        model.Charts.Add(new FinanceChart("finance-gateways", "درآمد بر اساس درگاه (تومان)", "donut",
            new ChartData(gateways.Select(x => x.Gateway).ToList(), [new ChartSeries("درآمد", gateways.Select(x => x.Amount).ToList())])));

        model.Notes.Add("درآمد فقط از سفارش‌های ثبت‌شده محاسبه می‌شود؛ شارژ کیف پول درآمد نیست.");
        model.Notes.Add("مبلغ فاکتور رسمی مالیات است و جدا از درآمد سفارش‌ها نمایش داده می‌شود.");
        model.Notes.Add("بازه تاریخ روی موجودی کیف پول اثر ندارد.");
        model.Missing.Add(NoFailures);
        model.Missing.Add("هزینه‌ها، کارمزد درگاه، تسویه بانکی و بهای تمام‌شده ثبت نمی‌شوند؛ بنابراین سود محاسبه نمی‌شود.");
        model.Missing.Add("عودت وجه به کارت مشتری و برداشت نقدی از کیف پول ثبت نمی‌شود.");
    }

    #endregion

    #region Revenue

    private async Task RevenueAsync(FinanceReportViewModel model, FinanceQuery query, CancellationToken ct)
    {
        var current = await repository.GetSalesTotalsAsync(query.From, query.To, ct);
        var daily = await repository.GetDailySalesAsync(query.From, query.To, ct);
        var plans = await repository.GetPlanSalesAsync(query.From, query.To, ct);
        var gateways = await repository.GetGatewayRevenueAsync(query.From, query.To, ct);
        var customers = await repository.GetCustomersAsync(query.From, query.To, TopCustomers, ct);
        var conversion = await repository.GetOrderConversionAsync(query.From, query.To, ct);

        model.Cards.Add(new FinanceCard("فروش ناخالص", Money(current.Gross), "primary"));
        model.Cards.Add(new FinanceCard("تخفیف", Money(current.Discount), "warning", Percent(current.Discount, current.Gross) + " از فروش ناخالص"));
        model.Cards.Add(new FinanceCard("درآمد خالص", Money(current.Net), "success"));
        await AddTaxCardsAsync(model, query, ct);
        model.Cards.Add(new FinanceCard("تعداد سفارش", current.Count.ToString("#,0"), "info"));
        model.Cards.Add(new FinanceCard("میانگین ارزش سفارش", Money(Average(current.Net, current.Count)), "secondary"));
        model.Cards.Add(new FinanceCard("مشتریان خریدار", customers.Customers.ToString("#,0"), "primary", $"{customers.RepeatCustomers:#,0} مشتری تکراری"));
        model.Cards.Add(new FinanceCard("تبدیل پرداخت درگاهی به سفارش", Percent(conversion.Completed, conversion.Attempts), "info",
            $"{conversion.Attempts:#,0} تلاش، {conversion.Paid:#,0} پرداخت موفق"));

        var buckets = Buckets(daily, query.Filter.GroupBy, query.From, query.To);
        model.Charts.Add(TrendChart("finance-trend", $"روند درآمد خالص ({query.Filter.GroupBy.GetEnumName()}) - تومان", buckets));
        model.Charts.Add(new FinanceChart("finance-plans", "سهم طرح‌ها از درآمد (تومان)", "donut",
            new ChartData(plans.Select(x => $"{x.Plan} - {x.Length}").ToList(), [new ChartSeries("درآمد", plans.Select(x => x.Totals.Net).ToList())])));

        if (TryRange(query.Filter.CompareFrom, query.Filter.CompareTo, out var cFrom, out var cTo) && (cFrom is not null || cTo is not null))
        {
            var previous = await repository.GetSalesTotalsAsync(cFrom, cTo, ct);
            model.Sections.Add(new FinanceTable($"مقایسه با بازه {PeriodTitle(cFrom, cTo)}", ["شاخص", "بازه انتخابی", "بازه مقایسه", "رشد"],
            [
                Row("درآمد خالص", current.Net, previous.Net, Growth(previous.Net, current.Net)),
                Row("فروش ناخالص", current.Gross, previous.Gross, Growth(previous.Gross, current.Gross)),
                Row("تعداد سفارش", current.Count, previous.Count, Growth(previous.Count, current.Count))
            ]));
        }

        model.Sections.Add(new FinanceTable("فروش به تفکیک طرح", ["طرح", "مدت", "سفارش", "فروش ناخالص", "تخفیف", "درآمد خالص", "سهم"],
            plans.Select(x => Row(x.Plan, x.Length, x.Totals.Count, x.Totals.Gross, x.Totals.Discount, x.Totals.Net, Percent(x.Totals.Net, current.Net))).ToList()));
        model.Sections.Add(new FinanceTable("درآمد به تفکیک درگاه", ["درگاه", "تعداد پرداخت موفق", "مبلغ"],
            gateways.Select(x => Row(x.Gateway, x.Count, x.Amount)).ToList()));
        model.Sections.Add(new FinanceTable($"برترین مشتریان ({TopCustomers})", ["مشتری", "سفارش", "درآمد خالص", "آخرین خرید"],
            customers.Top.Select(x => new FinanceRow([x.Name, x.Orders, x.Net, x.LastOrder], new FinanceLink("Finance", "Orders", x.UserId.ToString()))).ToList()));
        model.Sections.Add(new FinanceTable($"درآمد به تفکیک {query.Filter.GroupBy.GetEnumName()}", ["دوره", "سفارش", "فروش ناخالص", "تخفیف", "درآمد خالص"],
            buckets.Select(x => Row(x.Title, x.Totals.Count, x.Totals.Gross, x.Totals.Discount, x.Totals.Net)).ToList()));
        model.Notes.Add("طرح‌های رایگان درآمد و سفارش نیستند و در این گزارش نمی‌آیند.");
    }

    private record Bucket(string Title, SalesTotals Totals);

    /// <summary>Every period between the first and last day, empty ones included, so growth compares neighbours.</summary>
    private static List<Bucket> Buckets(List<SalesDay> days, FinanceGroupBy groupBy, DateTime? from, DateTime? to)
    {
        if (days.Count == 0) return [];

        var first = from ?? days[0].Day;
        var tomorrow = DashboardCalendar.Today.AddDays(1);
        var end = to is { } t && t < tomorrow ? t : tomorrow;
        if (end <= days[^1].Day) end = days[^1].Day.AddDays(1);
        // a mistyped year must not create hundreds of thousands of empty rows
        if (first < days[0].Day.AddYears(-1)) first = days[0].Day;

        var byDay = days.ToDictionary(x => x.Day);
        return DashboardCalendar.Days(first, end)
            .GroupBy(day => BucketTitle(day, groupBy))
            .Select(g =>
            {
                var sales = g.Where(byDay.ContainsKey).Select(day => byDay[day]).ToList();
                return new Bucket(g.Key, new SalesTotals(sales.Sum(x => x.Count), sales.Sum(x => x.Gross), sales.Sum(x => x.Discount), sales.Sum(x => x.Net)));
            }).ToList();
    }

    private static string BucketTitle(DateTime day, FinanceGroupBy groupBy) => groupBy switch
    {
        FinanceGroupBy.Day => day.ToShamsi(),
        // the Persian week starts on Saturday
        FinanceGroupBy.Week => $"هفته {day.AddDays(-(((int)day.DayOfWeek + 1) % 7)).ToShamsi()}",
        FinanceGroupBy.Month => DashboardCalendar.MonthTitle(day),
        _ => $"سال {new System.Globalization.PersianCalendar().GetYear(day)}"
    };

    private static FinanceChart TrendChart(string id, string title, List<Bucket> buckets)
    {
        var shown = buckets.TakeLast(MaxChartPoints).ToList();
        return new FinanceChart(id, title, "area", new ChartData(shown.Select(x => x.Title).ToList(), [new ChartSeries("درآمد خالص", shown.Select(x => x.Totals.Net).ToList())]));
    }

    #endregion

    #region Lists

    private async Task PaymentsAsync(FinanceReportViewModel model, FinanceQuery query, int skip, CancellationToken ct)
    {
        var summary = await repository.GetPaymentSummaryAsync(query, ct);
        foreach (var status in Enum.GetValues<FinancePaymentStatus>())
        {
            var rows = summary.Where(x => x.Status == status).ToList();
            if (rows.Count == 0 && status == FinancePaymentStatus.Inconsistent) continue;
            model.Cards.Add(new FinanceCard(status.GetEnumName(), rows.Sum(x => x.Count).ToString("#,0"),
                status == FinancePaymentStatus.Successful ? "success" : status == FinancePaymentStatus.Pending ? "warning" : "danger", $"{Money(rows.Sum(x => x.Amount))} تومان"));
        }

        var page = await repository.GetPaymentsAsync(query, skip, query.Filter.PageSize, ct);
        model.TotalRows = page.Total;
        model.List = new FinanceTable("پرداخت‌ها", ["تاریخ", "کد پیگیری", "مرجع بانک", "کاربر", "نوع", "درگاه", "مبلغ", "وضعیت", "سفارش"],
            page.Items.Select(x => new FinanceRow([x.Date, x.TrackingCode, x.RefId, x.Owner, ((PaymentRequestType)x.Type).GetEnumName(), x.Gateway, x.Amount,
                FinanceRules.Status(x.Payed, x.TransactionStatus, x.ExpireTime, query.Now).GetEnumName(), x.OrderId], new FinanceLink("Finance", "Payment", x.Id.ToString()))).ToList());
        model.Missing.Add(NoFailures);
    }

    private async Task OrdersAsync(FinanceReportViewModel model, FinanceQuery query, bool onlyDiscounted, int skip, CancellationToken ct)
    {
        var totals = await repository.GetSalesTotalsAsync(query.From, query.To, ct);
        model.Cards.Add(new FinanceCard("سفارش‌ها", totals.Count.ToString("#,0"), "info"));
        model.Cards.Add(new FinanceCard("درآمد خالص", Money(totals.Net), "success"));
        model.Cards.Add(new FinanceCard("تخفیف", Money(totals.Discount), "warning"));

        var page = await repository.GetOrdersAsync(query, onlyDiscounted, skip, query.Filter.PageSize, ct);
        model.TotalRows = page.Total;
        model.List = OrderTable(onlyDiscounted ? "سفارش‌های دارای تخفیف" : "سفارش‌ها", page.Items);
    }

    private static FinanceTable OrderTable(string title, List<OrderListRow> orders) =>
        new(title, ["تاریخ", "کد پیگیری", "کاربر", "طرح", "مدت", "قیمت", "تخفیف", "مبلغ نهایی", "نوع تخفیف", "کد تخفیف"],
            orders.Select(x => new FinanceRow([x.Date, x.TrackingCode, x.Owner, x.Plan, x.Length, x.Gross, x.Discount, x.Net,
                x.DiscountType == 0 ? null : ((DiscountType)x.DiscountType).GetEnumName(), x.DiscountCode], new FinanceLink("Order", "Detail", x.Id.ToString()))).ToList());

    private async Task WalletsAsync(FinanceReportViewModel model, FinanceQuery query, int skip, CancellationToken ct)
    {
        var totals = await repository.GetWalletTotalsAsync(ct);
        model.Cards.Add(new FinanceCard("تعداد کیف پول", totals.Wallets.ToString("#,0"), "info"));
        model.Cards.Add(new FinanceCard("مجموع موجودی (اکنون)", Money(totals.Balance), "success"));

        var page = await repository.GetWalletsAsync(query, skip, query.Filter.PageSize, ct);
        model.TotalRows = page.Total;
        model.List = new FinanceTable("کیف پول‌ها", ["مالک", "موجودی", "مجموع واریز", "مجموع برداشت"],
            page.Items.Select(x => new FinanceRow([x.Owner, x.Balance, x.Deposits, x.Withdrawals], new FinanceLink("Finance", "WalletTransactions", x.UserId.ToString()))).ToList());
        model.Notes.Add("بازه تاریخ روی موجودی کیف پول اثر ندارد.");
    }

    private async Task WalletTransactionsAsync(FinanceReportViewModel model, FinanceQuery query, bool manualOnly, int skip, CancellationToken ct)
    {
        var flows = await repository.GetWalletFlowsAsync(query.From, query.To, ct);
        foreach (var flow in flows.OrderBy(x => x.Category))
            model.Cards.Add(new FinanceCard(flow.Category.GetEnumName(), Money(flow.Amount), "secondary", $"{flow.Count:#,0} تراکنش موفق"));

        var page = await repository.GetWalletTransactionsAsync(query, manualOnly, skip, query.Filter.PageSize, ct);
        model.TotalRows = page.Total;
        model.List = TransactionTable(manualOnly ? "اصلاحات دستی" : "تراکنش‌های کیف پول", page.Items);
    }

    private static FinanceTable TransactionTable(string title, List<WalletTransactionListRow> items) =>
        new(title, ["تاریخ", "کد پیگیری", "مالک", "دسته", "وضعیت", "مبلغ", "موجودی قبل", "موجودی بعد", "توضیح"],
            items.Select(x => new FinanceRow([x.Date, x.TrackingCode, x.Owner,
                FinanceRules.Categorize(x.Type, x.AdminUserId != null, x.OrderId != null, x.PaymentType, x.Case).GetEnumName(), TransactionStatusName(x.Status),
                x.Type == (int)WalletTransactionType.Deposit ? x.Amount : -x.Amount, x.BalanceBefore, x.BalanceAfter, x.Description],
                new FinanceLink("Finance", "Transaction", x.Id.ToString()))).ToList());

    private async Task AdjustmentsAsync(FinanceReportViewModel model, FinanceQuery query, int skip, CancellationToken ct)
    {
        await WalletTransactionsAsync(model, query, true, skip, ct);
        var changes = await repository.GetStatusChangesAsync(query, 0, AuditRowsShown, ct);
        model.Sections.Add(new FinanceTable($"تغییر وضعیت دستی تراکنش‌ها (تا {AuditRowsShown} مورد اخیر)",
            ["تاریخ", "تراکنش", "مدیر", "وضعیت قبل", "وضعیت جدید", "مبلغ", "موجودی قبل", "موجودی بعد", "دلیل"],
            changes.Items.Select(x => new FinanceRow([x.Date, x.TrackingCode, x.Admin, TransactionStatusName(x.OldStatus), TransactionStatusName(x.NewStatus), x.Amount, x.BalanceBefore, x.BalanceAfter, x.Description],
                new FinanceLink("Finance", "Transaction", x.TransactionId.ToString()))).ToList()));
    }

    private async Task DiscountsAsync(FinanceReportViewModel model, FinanceQuery query, int skip, CancellationToken ct)
    {
        var rows = await repository.GetDiscountSalesAsync(query.From, query.To, ct);
        model.Cards.Add(new FinanceCard("مجموع تخفیف داده‌شده", Money(rows.Sum(x => x.Totals.Discount)), "warning", $"{rows.Sum(x => x.Totals.Count):#,0} سفارش"));
        model.Sections.Add(new FinanceTable("تخفیف به تفکیک نوع و کد", ["نوع", "عنوان", "کد", "سفارش", "فروش ناخالص", "تخفیف", "درآمد خالص"],
            rows.Select(x => Row(((DiscountType)x.Type).GetEnumName(), x.Title, x.Code, x.Totals.Count, x.Totals.Gross, x.Totals.Discount, x.Totals.Net)).ToList()));
        await OrdersAsync(model, query, true, skip, ct);
    }

    #endregion

    #region Audit

    private async Task AuditAsync(FinanceReportViewModel model, FinanceQuery query, int skip, CancellationToken ct)
    {
        var counts = await repository.CountIssuesAsync(query, ct);
        model.Sections.Add(new FinanceTable("نتیجه کنترل‌ها", ["کنترل", "موارد"], counts.Select(x => Row(x.Key.GetEnumName(), x.Value)).ToList()));
        model.Cards.Add(new FinanceCard("کنترل‌های دارای مورد", counts.Count(x => x.Value > 0 && x.Key != FinanceCheck.AdminStatusChange).ToString(), counts.Any(x => x.Value > 0 && x.Key != FinanceCheck.AdminStatusChange) ? "danger" : "success"));

        if (query.Filter.Check is { } check)
        {
            var page = await repository.GetIssuesAsync(check, query, skip, query.Filter.PageSize, ct);
            model.TotalRows = page.Total;
            model.List = new FinanceTable(check.GetEnumName(), ["تاریخ", "مرجع", "مالک", "مبلغ", "مبلغ مورد انتظار"],
                page.Items.Select(x => new FinanceRow([x.Date, x.Reference, x.Owner, x.Amount, x.Expected],
                    string.IsNullOrEmpty(x.Id) ? null : new FinanceLink(x.Controller, x.Action, x.Id))).ToList());
        }
    }

    #endregion

    #region Details

    public async Task<Result<FinanceDetailViewModel>> GetPaymentAsync(Guid id, CancellationToken ct = default)
    {
        var payment = await repository.GetPaymentAsync(id, ct);
        if (payment is null) return Result.Failure<FinanceDetailViewModel>(ErrorMessages.NotFoundError);

        var model = new FinanceDetailViewModel { Title = $"پرداخت {payment.WalletTransaction.TrackingCode}" };
        model.Fields.Add(("تاریخ", payment.CreatedDate));
        model.Fields.Add(("پرداخت‌کننده", UserTitle(payment.User)));
        model.Fields.Add(("نوع", payment.Type.GetEnumName()));
        model.Fields.Add(("درگاه", payment.Gateway?.Title));
        model.Fields.Add(("مبلغ", payment.Price));
        model.Fields.Add(("وضعیت", FinanceRules.Status(payment.Payed, (int)payment.WalletTransaction.Status, payment.WalletTransaction.ExpireTime, DateTime.Now).GetEnumName()));
        model.Fields.Add(("مرجع بانک", payment.RefId));
        model.Fields.Add(("شماره کارت", payment.CardNumber));
        model.Fields.Add(("تأیید شده", payment.IsValidated ? "بله" : "خیر"));
        if (payment.OrderId is { } orderId) model.Links.Add(new FinanceLink("Order", "Detail", orderId.ToString()));
        model.Links.Add(new FinanceLink("Finance", "Transaction", payment.WalletTransactionId.ToString()));

        if (!string.IsNullOrWhiteSpace(payment.GatewayRequestPaymentResult)) model.RawData.Add(("پاسخ درخواست پرداخت", payment.GatewayRequestPaymentResult));
        if (!string.IsNullOrWhiteSpace(payment.GatewayCallbackResult)) model.RawData.Add(("پاسخ بازگشت از بانک", payment.GatewayCallbackResult));
        if (!string.IsNullOrWhiteSpace(payment.GatewayVerifyResult)) model.RawData.Add(("پاسخ تأیید پرداخت", payment.GatewayVerifyResult));
        return model;
    }

    public async Task<Result<FinanceDetailViewModel>> GetTransactionAsync(int id, CancellationToken ct = default)
    {
        var t = await repository.GetTransactionAsync(id, ct);
        if (t is null) return Result.Failure<FinanceDetailViewModel>(ErrorMessages.NotFoundError);

        var model = new FinanceDetailViewModel { Title = $"تراکنش {t.TrackingCode}" };
        model.Fields.Add(("تاریخ", t.CreatedDate));
        model.Fields.Add(("مالک", UserTitle(t.User)));
        model.Fields.Add(("دسته", FinanceRules.Categorize((int)t.Type, t.AdminUserId != null, t.OrderId != null, t.PaymentRequest == null ? null : (int)t.PaymentRequest.Type, (int?)t.Case).GetEnumName()));
        model.Fields.Add(("وضعیت", TransactionStatusName((int)t.Status)));
        model.Fields.Add(("مبلغ", t.Price));
        model.Fields.Add(("موجودی قبل", t.BalanceBefore));
        model.Fields.Add(("موجودی بعد", t.BalanceAfter));
        model.Fields.Add(("ثبت‌شده توسط مدیر", t.AdminUser is null ? null : UserTitle(t.AdminUser)));
        model.Fields.Add(("توضیح", t.Description));
        model.Fields.Add(("IP", t.IP));
        if (t.OrderId is { } orderId) model.Links.Add(new FinanceLink("Order", "Detail", orderId.ToString()));
        if (t.PaymentRequest is { } p) model.Links.Add(new FinanceLink("Finance", "Payment", p.Id.ToString()));
        return model;
    }

    #endregion

    #region Helpers

    private static FinanceRow Row(params object?[] cells) => new(cells);
    private static string Money(decimal value) => value.ToString("#,0");
    private static decimal Average(decimal total, int count) => count == 0 ? 0 : Math.Round(total / count);
    private static string Percent(decimal part, decimal whole) => whole == 0 ? "—" : $"{part / whole:P1}";
    private static string Growth(decimal previous, decimal current) => previous == 0 ? "—" : $"{(current - previous) / previous:+0.#%;-0.#%;0%}";

    private static string TransactionStatusName(int status) => (WalletTransactionStatus)status switch
    {
        WalletTransactionStatus.Successful => "موفق",
        WalletTransactionStatus.Failed => "ناموفق",
        _ => "در انتظار"
    };

    private static string UserTitle(Domain.Models.User.User? user) =>
        user is null ? "—" : string.IsNullOrWhiteSpace(user.FirstName + user.LastName) ? user.Mobile : $"{user.FirstName} {user.LastName} ({user.Mobile})".Trim();

    #endregion
}
