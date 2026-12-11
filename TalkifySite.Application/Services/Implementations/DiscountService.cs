using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.DiscountMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.Discount;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Discount;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Implementations;

public class DiscountService(
    IDiscountRepository discountRepository,
    IDiscountUserMappingsRepository discountUserMappingsRepository,
    IDiscountPlanMappingsRepository discountPlanMappingsRepository,
    IDiscountPlanItemMappingsRepository discountPlanItemMappingsRepository) : IDiscountService
{
    public async Task<Result<AdminFilterDiscountViewModel>> FilterAsync(AdminFilterDiscountViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<Discount>();
        var orders = Filter.GenerateOrders<Discount>();

        #region Filter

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

        await discountRepository.FilterAsync(filter, conditions, x => x.MapToAdminDiscountViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(CreateDiscountViewModel model)
    {
        #region convert dates

        var gregorianStartDate = new DateTime?();
        var gregorianEndDate = new DateTime?();

        if (model.StartDateUtc is not null)
            gregorianStartDate = model.StartDateUtc?.ToMiladiDateTime();

        if (model.EndDateUtc is not null)
            gregorianEndDate = model.EndDateUtc?.ToMiladiDateTime();

        #endregion

        #region Validations

        if ((model.Percent is null or 0) && (model.Amount is null or 0))
            return Result.Failure(ErrorMessages.PercentOrAmountMustFill);

        if (gregorianStartDate is not null && gregorianStartDate.Value.Date <= DateTime.UtcNow.Date)
            return Result.Failure(ErrorMessages.StartDateCanNotBeLessThanToday);

        if (gregorianStartDate is not null && gregorianEndDate is not null &&
            gregorianEndDate.Value.Date < gregorianStartDate.Value.Date)
            return Result.Failure(ErrorMessages.EndDateMustBeGreaterThanOrEqualStartDate);

        if (gregorianEndDate is not null && gregorianEndDate.Value.Date <= DateTime.UtcNow.Date)
            return Result.Failure(ErrorMessages.EndDateCanNotBeLessThanToday);

        #endregion

        var discount = model.MapToDiscount(gregorianStartDate, gregorianEndDate);

        await discountRepository.InsertAsync(discount);
        await discountRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<UpdateDiscountViewModel>> FillModelForUpdateAsync(int id)
    {
        if (id < 1)
            return Result.Failure<UpdateDiscountViewModel>(ErrorMessages.BadRequestError);

        var discount = await discountRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (discount is null)
            return Result.Failure<UpdateDiscountViewModel>(ErrorMessages.NotFoundError);

        return discount.MapToAdminUpdateDiscountViewModel();
    }

    public async Task<Result> UpdateAsync(UpdateDiscountViewModel model)
    {
        #region convert dates

        var gregorianStartDate = new DateTime?();
        var gregorianEndDate = new DateTime?();

        if (model.StartDateUtc is not null)
            gregorianStartDate = model.StartDateUtc?.ToMiladiDateTime();

        if (model.EndDateUtc is not null)
            gregorianEndDate = model.EndDateUtc?.ToMiladiDateTime();

        #endregion

        #region Validations

        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        if ((model.Percent is null or 0) && (model.Amount is null or 0))
            return Result.Failure(ErrorMessages.PercentOrAmountMustFill);

        if (gregorianStartDate is not null && gregorianStartDate.Value.Date <= DateTime.UtcNow.Date)
            return Result.Failure(ErrorMessages.StartDateCanNotBeLessThanToday);

        if (gregorianStartDate is not null && gregorianEndDate is not null &&
            gregorianEndDate.Value.Date < gregorianStartDate.Value.Date)
            return Result.Failure(ErrorMessages.EndDateMustBeGreaterThanOrEqualStartDate);

        if (gregorianEndDate is not null && gregorianEndDate.Value.Date <= DateTime.UtcNow.Date)
            return Result.Failure(ErrorMessages.EndDateCanNotBeLessThanToday);

        #endregion


        var discount = await discountRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (discount is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        discount.UpdateDiscount(model, gregorianStartDate, gregorianEndDate);

        discountRepository.Update(discount);
        await discountRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var discount = await discountRepository.GetByIdAsync(id);

        if (discount is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = discountRepository.SoftDeleteOrRecover(discount);
        await discountRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<List<DiscountViewModel>>> GetByCodeAndUserIdAsync(string code, int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<string> GetUserIdsJoinByCommaAsync(int itemId)
    {
        if (itemId < 1) return string.Empty;

        var userIds = await discountUserMappingsRepository
            .GetAllAsync(s => s.UserId, s => s.DiscountId == itemId && !s.User.IsDeleted);

        if (userIds is null) return string.Empty;

        return string.Join(",", userIds);
    }

    public async Task<string> GetPlannsIdsJoinByCommaAsync(int itemId)
    {
        if (itemId < 1) return string.Empty;

        var planIds = await discountPlanMappingsRepository
            .GetAllAsync(s => s.PlanId, s => s.DiscountId == itemId && !s.Plan.IsDeleted);

        if (planIds is null) return string.Empty;

        return string.Join(",", planIds);
    }

    public async Task<string> GetPlanItemsIdsJoinByCommaAsync(int itemId)
    {
        if (itemId < 1) return string.Empty;

        var planItemIds = await discountPlanItemMappingsRepository
            .GetAllAsync(s => s.PlanItemId, s => s.DiscountId == itemId && !s.PlanItem.IsDeleted);

        if (planItemIds is null) return string.Empty;

        return string.Join(",", planItemIds);
    }

    public async Task<Result> SetUserToDiscountAsync(SetUserToDiscountViewModel model)
    {
        if (model.DiscountId < 1) return Result.Failure(ErrorMessages.SomethingWentWrong);

        await discountUserMappingsRepository.ExecuteDeleteRange(s => s.DiscountId == model.DiscountId);

        var userIds = model.UserIds?.ConvertStringToShortList();

        if (userIds is not null && userIds.Any())
        {
            var mappings = userIds.Select(s => new DiscountUserMapping
            {
                DiscountId = model.DiscountId,
                UserId = s
            }).ToList();
            await discountUserMappingsRepository.InsertRangeAsync(mappings);
            await discountUserMappingsRepository.SaveChangesAsync();
        }

        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    public async Task<Result> SetPlanToDiscountAsync(SetPlanToDiscountViewModel model)
    {
        if (model.DiscountId < 1) return Result.Failure(ErrorMessages.SomethingWentWrong);

        await discountUserMappingsRepository.ExecuteDeleteRange(s => s.DiscountId == model.DiscountId);

        var planIds = model.PlanIds?.ConvertStringToShortList();

        if (planIds is not null && planIds.Any())
        {
            var mappings = planIds.Select(s => new DiscountPlanMapping
            {
                DiscountId = model.DiscountId,
                PlanId = s
            }).ToList();
            await discountPlanMappingsRepository.InsertRangeAsync(mappings);
            await discountPlanMappingsRepository.SaveChangesAsync();
        }

        return Result.Success(SuccessMessages.SuccessfullyDone);    
    }


    public async Task<Result> SetPlanItemToDiscountAsync(SetPlanItemToDiscountViewModel model)
    {
        if (model.DiscountId < 1) return Result.Failure(ErrorMessages.SomethingWentWrong);

        await discountUserMappingsRepository.ExecuteDeleteRange(s => s.DiscountId == model.DiscountId);

        var planItemIds = model.PlanItemIds?.ConvertStringToShortList();

        if (planItemIds is not null && planItemIds.Any())
        {
            var mappings = planItemIds.Select(s => new DiscountPlanItemMapping
            {
                DiscountId = model.DiscountId,
                PlanItemId = s
            }).ToList();
            await discountPlanItemMappingsRepository.InsertRangeAsync(mappings);
            await discountUserMappingsRepository.SaveChangesAsync();
        }

        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    public async Task<bool> CheckIfDiscountHasCode(int discountid)
    {
        return await discountRepository.CheckIfDiscountHasCode(discountid);
    }
}