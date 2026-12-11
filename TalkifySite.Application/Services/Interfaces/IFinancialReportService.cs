using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Finance;

namespace TalkifySite.Application.Services.Interfaces;

public interface IFinancialReportService
{
    Task<FinanceReportViewModel> GetAsync(FinanceReportType type, FinanceFilterViewModel filter, CancellationToken ct = default);

    /// <summary>One table of a report for Excel or PDF. table -1 is the paged list, 0.. are the sections.</summary>
    Task<Result<FinanceTable>> GetExportTableAsync(FinanceReportType type, FinanceFilterViewModel filter, int table, int maxRows, CancellationToken ct = default);

    Task<Result<FinanceDetailViewModel>> GetPaymentAsync(Guid id, CancellationToken ct = default);
    Task<Result<FinanceDetailViewModel>> GetTransactionAsync(int id, CancellationToken ct = default);
}
