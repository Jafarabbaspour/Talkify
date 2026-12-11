using Ardalis.GuardClauses;
using TalkifySite.Application.Mappers.PlanMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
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
        
        var orders = Filter.GenerateOrders<PlanItem>();

        #region Filter


        if (filter.CountOfUsersFrom is not null)
        {
            conditions.Add(s => s.CountOfUsers >= filter.CountOfUsersFrom);
        }
        if (filter.CountOfUsersTo is not null)
        {
            conditions.Add(s => s.CountOfUsers <= filter.CountOfUsersFrom);
        }
        if (filter.CountOfGiftUsersFrom is not null)
        {
            conditions.Add(s => s.CountOfUsers >= filter.CountOfUsersFrom);
        }
        if (filter.CountOfGiftUsersTo is not null)
        {
            conditions.Add(s => s.CountOfUsers <= filter.CountOfUsersFrom);
        }
        if (filter.PriceFrom is not null)
        {
            conditions.Add(s => s.Price >= filter.CountOfUsersFrom);
        }
        if (filter.PriceTo is not null)
        {
            conditions.Add(s => s.Price <= filter.CountOfUsersFrom);
        }
       
        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted:
                conditions.Add(x => !x.IsDeleted);
                break;
            case DeleteStatus.All:
                break;
            case DeleteStatus.Deleted:
                conditions.Add(x => x.IsDeleted);
                break;
        }

        switch (filter.FilterOrderBy)
        {
            case FilterOrderBy.Descending:
                orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);
                break;

            case FilterOrderBy.Ascending:
                orders.Add(x => x.CreatedDate);
                break;
        }

        #endregion

        await planItemRepository.FilterAsync(filter, conditions, x => x.MapToAdminPlanItemViewModel(), orders);
        return filter;
    }

    public async Task<Result<AdminFilterPlanItemViewModel>> FilterModalAsync(AdminFilterPlanItemViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<PlanItem>();
        
        var orders = Filter.GenerateOrders<PlanItem>();

        #region Filter


        if (filter.CountOfUsersFrom is not null)
        {
            conditions.Add(s => s.CountOfUsers >= filter.CountOfUsersFrom);
        }
        if (filter.CountOfUsersTo is not null)
        {
            conditions.Add(s => s.CountOfUsers <= filter.CountOfUsersFrom);
        }
        if (filter.CountOfGiftUsersFrom is not null)
        {
            conditions.Add(s => s.CountOfUsers >= filter.CountOfUsersFrom);
        }
        if (filter.CountOfGiftUsersTo is not null)
        {
            conditions.Add(s => s.CountOfUsers <= filter.CountOfUsersFrom);
        }
        if (filter.PriceFrom is not null)
        {
            conditions.Add(s => s.Price >= filter.CountOfUsersFrom);
        }
        if (filter.PriceTo is not null)
        {
            conditions.Add(s => s.Price <= filter.CountOfUsersFrom);
        }
       
        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted:
                conditions.Add(x => !x.IsDeleted);
                break;
            case DeleteStatus.All:
                break;
            case DeleteStatus.Deleted:
                conditions.Add(x => x.IsDeleted);
                break;
        }

        switch (filter.FilterOrderBy)
        {
            case FilterOrderBy.Descending:
                orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);
                break;

            case FilterOrderBy.Ascending:
                orders.Add(x => x.CreatedDate);
                break;
        }

        #endregion

        await planItemRepository.FilterAsync(filter, conditions, x => x.MapToAdminPlanItemViewModel(), orders);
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