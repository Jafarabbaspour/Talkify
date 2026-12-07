

using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Reportage;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IReportageService
{
    Task<AdminSideFilterReportageViewModel> AdminFilterAsync(AdminSideFilterReportageViewModel filter);

    Task<Result> CreateReportageAsync(AdminSideCreateReportageViewModel model);

    Task<Result<AdminSideUpdateReportageViewModel>> FillModelForEditAsync(short id);

    Task<Result> UpdateReportageAsync(AdminSideUpdateReportageViewModel  model);

    Task<Result> DeleteOrRecoverReportageAsync(short id);
}