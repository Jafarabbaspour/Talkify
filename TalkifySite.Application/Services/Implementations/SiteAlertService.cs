using System.Linq.Expressions;
using TalkifySite.Application.Mappers.SiteAlertMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.SiteAlerts;
using TalkifySite.Domain.Models.SiteAlerts;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.SiteAlerts;

namespace TalkifySite.Application.Services.Implementations;

public class SiteAlertService(ISiteAlertRepository siteAlertRepository) : ISiteAlertService
{
    // user panel destinations start here (see SiteAlertDestination)
    private const short FirstUserpanelDestination = 101;

    #region Admin

    public async Task<Result<AdminFilterSiteAlertViewModel>> FilterAsync(AdminFilterSiteAlertViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<SiteAlert>();
        var orders = Filter.GenerateOrders<SiteAlert>();

        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted:
                conditions.Add(x => !x.IsDeleted);
                break;
            case DeleteStatus.Deleted:
                conditions.Add(x => x.IsDeleted);
                break;
        }

        if (filter.FilterOrderBy == FilterOrderBy.Ascending)
            orders.Add(x => x.CreatedDate);
        else
            orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);

        await siteAlertRepository.FilterAsync(filter, conditions, x => x.MapToAdminSiteAlertViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(AdminSaveSiteAlertViewModel model)
    {
        await siteAlertRepository.InsertAsync(model.MapToSiteAlert());
        await siteAlertRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<AdminSaveSiteAlertViewModel>> FillModelForUpdateAsync(int id)
    {
        if (id < 1)
            return Result.Failure<AdminSaveSiteAlertViewModel>(ErrorMessages.BadRequestError);

        var alert = await siteAlertRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (alert is null)
            return Result.Failure<AdminSaveSiteAlertViewModel>(ErrorMessages.NotFoundError);

        return alert.MapToAdminSaveSiteAlertViewModel();
    }

    public async Task<Result> UpdateAsync(AdminSaveSiteAlertViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var alert = await siteAlertRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (alert is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        alert.UpdateSiteAlert(model);

        siteAlertRepository.Update(alert);
        await siteAlertRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(int id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var alert = await siteAlertRepository.GetByIdAsync(id);

        if (alert is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = siteAlertRepository.SoftDeleteOrRecover(alert);
        await siteAlertRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    #endregion

    #region Client

    public async Task<List<ClientSiteAlertViewModel>> GetByDestinationAsync(SiteAlertDestination destination,
        CancellationToken cancellationToken = default)
    {
        var isUserpanel = (short)destination >= FirstUserpanelDestination;

        // an "all pages" alert is already shown by the layout, so it is left out here
        return await GetShownAsync(
            x => !x.IsDeleted && x.Destination == destination
                 && !(isUserpanel ? x.ShowInAllUserpanelPages : x.ShowInAllSitePages),
            cancellationToken);
    }

    public Task<List<ClientSiteAlertViewModel>> GetForAllPagesAsync(bool isUserpanel,
        CancellationToken cancellationToken = default) =>
        GetShownAsync(
            x => !x.IsDeleted && (isUserpanel ? x.ShowInAllUserpanelPages : x.ShowInAllSitePages),
            cancellationToken);

    private async Task<List<ClientSiteAlertViewModel>> GetShownAsync(Expression<Func<SiteAlert, bool>> condition,
        CancellationToken cancellationToken)
    {
        var orders = Filter.GenerateOrders<SiteAlert>();
        orders.Add(x => x.CreatedDate);

        return await siteAlertRepository.GetAllAsync(
            x => x.MapToClientSiteAlertViewModel(), condition, orders, cancellationToken);
    }

    #endregion
}
