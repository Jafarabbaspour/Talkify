

using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Reportage;

namespace TalkifySite.Application.Services.Interfaces;

public interface IReportageService
{
    Task<AdminSideFilterReportageViewModel> AdminFilterAsync(AdminSideFilterReportageViewModel filter);

    Task<Result> CreateReportageAsync(AdminSideCreateReportageViewModel model);

    Task<Result<AdminSideUpdateReportageViewModel>> FillModelForEditAsync(short id);

    Task<Result> UpdateReportageAsync(AdminSideUpdateReportageViewModel  model);

    Task<Result> DeleteOrRecoverReportageAsync(short id);
}