using TalkifySite.Domain.Enums.SiteAlerts;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.SiteAlerts;

namespace TalkifySite.Application.Services.Interfaces;

public interface ISiteAlertService
{
    #region Admin

    Task<Result<AdminFilterSiteAlertViewModel>> FilterAsync(AdminFilterSiteAlertViewModel filter);
    Task<Result> CreateAsync(AdminSaveSiteAlertViewModel model);
    Task<Result<AdminSaveSiteAlertViewModel>> FillModelForUpdateAsync(int id);
    Task<Result> UpdateAsync(AdminSaveSiteAlertViewModel model);
    Task<Result> DeleteOrRecoverAsync(int id);

    #endregion

    #region Client

    /// <summary>Alerts of one place only; the "all pages" ones come from <see cref="GetForAllPagesAsync"/>.</summary>
    Task<List<ClientSiteAlertViewModel>> GetByDestinationAsync(SiteAlertDestination destination,
        CancellationToken cancellationToken = default);

    /// <summary>The "all user panel pages" or "all site pages" alerts, shown once by the layout.</summary>
    Task<List<ClientSiteAlertViewModel>> GetForAllPagesAsync(bool isUserpanel,
        CancellationToken cancellationToken = default);

    #endregion
}
