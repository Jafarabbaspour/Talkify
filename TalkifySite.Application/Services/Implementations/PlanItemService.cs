using Ardalis.GuardClauses;
using TalkifySite.Application.Mappers.PlanMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Implementations;

public class PlanItemService(IPlanItemRepository planItemRepository) : IPlanItemService
{
    public async Task<Result<AdminFilterPlanItemViewModel>> FilterAsync(AdminFilterPlanItemViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<PlanItem>();
        conditions.Add(pi => pi.PlanId == filter.PlanId);
        var orders = ApplyFilter(filter, conditions);

        await planItemRepository.FilterAsync(filter, conditions, x => x.MapToAdminPlanItemViewModel(), orders, default, "Plan");
        return filter;
    }

    private static OrderConditions<PlanItem> ApplyFilter(AdminFilterPlanItemViewModel filter, FilterConditions<PlanItem> conditions)
    {
        if (filter.CountOfUsersFrom is { } usersFrom) conditions.Add(s => s.CountOfUsers >= usersFrom);
        if (filter.CountOfUsersTo is { } usersTo) conditions.Add(s => s.CountOfUsers <= usersTo);
        if (filter.CountOfGiftUsersFrom is { } giftFrom) conditions.Add(s => s.CountOfGiftUsers >= giftFrom);
        if (filter.CountOfGiftUsersTo is { } giftTo) conditions.Add(s => s.CountOfGiftUsers <= giftTo);
        if (filter.PriceFrom is { } priceFrom) conditions.Add(s => s.Price >= priceFrom);
        if (filter.PriceTo is { } priceTo) conditions.Add(s => s.Price <= priceTo);
        if (filter.PlanIds is { Count: > 0 } planIds) conditions.Add(s => planIds.Contains(s.PlanId));
        if (filter.PlanLength != FilterPlanLength.All)
        {
            // FilterPlanLength is PlanLength shifted by one for its "all" entry
            var length = (PlanLength)((int)filter.PlanLength - 1);
            conditions.Add(s => s.PlanLength == length);
        }

        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted: conditions.Add(x => !x.IsDeleted); break;
            case DeleteStatus.Deleted: conditions.Add(x => x.IsDeleted); break;
        }

        var orders = Filter.GenerateOrders<PlanItem>();
        var direction = filter.FilterOrderBy == FilterOrderBy.Descending ? FilterOrderBy.Descending : FilterOrderBy.Ascending;
        orders.Add(x => x.PlanId, direction);
        orders.Add(x => x.CountOfUsers);
        orders.Add(x => x.PlanLength);
        orders.Add(x => x.MaxCameras);
        return orders;
    }

    public async Task<Result<AdminFilterPlanItemViewModel>> FilterModalAsync(AdminFilterPlanItemViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<PlanItem>();
        var orders = ApplyFilter(filter, conditions);

        await planItemRepository.FilterAsync(filter, conditions, x => x.MapToAdminPlanItemViewModel(), orders, default, "Plan");
        return filter;    }

    public async Task<Result> CreateAsync(CreatePlanItemViewModel model)
    {
        var PlanItem = model.MapToPlanItem();

        // #region Gurad
        //
        // model.Price = Guard.Against.NegativeOrZero(model.Price);
        //
        //
        // #endregion
        
        await planItemRepository.InsertAsync(PlanItem);
        await planItemRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<UpdatePlanItemViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<UpdatePlanItemViewModel>(ErrorMessages.BadRequestError);

        var PlanItem = await planItemRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (PlanItem is null)
            return Result.Failure<UpdatePlanItemViewModel>(ErrorMessages.NotFoundError);

        return PlanItem.MapToAdminUpdatePlanItemViewModel();
    }

    public async Task<Result> UpdateAsync(UpdatePlanItemViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var PlanItem = await planItemRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (PlanItem is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        PlanItem.UpdatePlanItem(model);

        planItemRepository.Update(PlanItem);
        await planItemRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var PlanItem = await planItemRepository.GetByIdAsync(id);

        if (PlanItem is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = planItemRepository.SoftDeleteOrRecover(PlanItem);
        await planItemRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<List<PlanItemViewModel>>> GetBySlugAsync(string slug)
    {
        throw new NotImplementedException();
    }
}