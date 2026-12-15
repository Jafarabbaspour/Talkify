using TalkifySite.Domain.Models.PaymentRequest;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.ViewModels.Finance;

namespace TalkifySite.Domain.Contracts;

/// <summary>Read only. One DbContext, so callers await these one by one.</summary>
public interface IFinancialReportRepository
{
    Task<Dictionary<short, string>> GetGatewaysAsync(CancellationToken ct = default);

    Task<SalesTotals> GetSalesTotalsAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<TaxTotals> GetTaxTotalsAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<List<SalesDay>> GetDailySalesAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<List<PlanSalesRow>> GetPlanSalesAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<List<GatewayRevenueRow>> GetGatewayRevenueAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<CustomerSummary> GetCustomersAsync(DateTime? from, DateTime? to, int top, CancellationToken ct = default);
    Task<List<DiscountCodeRow>> GetDiscountSalesAsync(DateTime? from, DateTime? to, CancellationToken ct = default);

    Task<List<PaymentStatusRow>> GetPaymentSummaryAsync(FinanceQuery query, CancellationToken ct = default);
    Task<GatewayConversion> GetOrderConversionAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<List<WalletCategoryRow>> GetWalletFlowsAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<WalletTotals> GetWalletTotalsAsync(CancellationToken ct = default);

    Task<FinancePage<PaymentListRow>> GetPaymentsAsync(FinanceQuery query, int skip, int take, CancellationToken ct = default);
    Task<FinancePage<OrderListRow>> GetOrdersAsync(FinanceQuery query, bool onlyDiscounted, int skip, int take, CancellationToken ct = default);
    Task<FinancePage<WalletListRow>> GetWalletsAsync(FinanceQuery query, int skip, int take, CancellationToken ct = default);
    Task<FinancePage<WalletTransactionListRow>> GetWalletTransactionsAsync(FinanceQuery query, bool manualOnly, int skip, int take, CancellationToken ct = default);
    Task<FinancePage<StatusChangeRow>> GetStatusChangesAsync(FinanceQuery query, int skip, int take, CancellationToken ct = default);

    /// <summary>How many records each audit check flags, in the period.</summary>
    Task<Dictionary<FinanceCheck, int>> CountIssuesAsync(FinanceQuery query, CancellationToken ct = default);
    Task<FinancePage<FinanceIssue>> GetIssuesAsync(FinanceCheck check, FinanceQuery query, int skip, int take, CancellationToken ct = default);

    Task<PaymentRequest?> GetPaymentAsync(Guid id, CancellationToken ct = default);
    Task<WalletTransaction?> GetTransactionAsync(int id, CancellationToken ct = default);
}
