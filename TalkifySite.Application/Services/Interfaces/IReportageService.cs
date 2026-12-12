using TalkifySite.Domain.Enums.Reportage;
using TalkifySite.Domain.ViewModels.Reportage;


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

    /// <summary>Banners that may be shown at this place right now.</summary>
    Task<List<ClientReportageViewModel>> GetForPlacementAsync(ReportagePlacement placement,
        CancellationToken cancellationToken = default);
}