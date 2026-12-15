using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.DiscountMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Discount;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Discount;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Implementations;

public class DiscountService(
    IDiscountRepository discountRepository,
    IDiscountUserMappingsRepository discountUserMappingsRepository,
    IDiscountPlanMappingsRepository discountPlanMappingsRepository,
    IDiscountPlanItemMappingsRepository discountPlanItemMappingsRepository,
    IPlanItemRepository planItemRepository) : IDiscountService
{
    private const string PlanFirstMessage = "ابتدا پلن‌های این تخفیف را انتخاب کنید.";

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

        if (filter.Entities is { Count: > 0 })
        {
            var ids = filter.Entities.Select(d => d.Id).ToList();
            var withPlans = (await discountPlanMappingsRepository.GetAllAsync(m => m.DiscountId, m => ids.Contains(m.DiscountId)) ?? []).ToHashSet();
            foreach (var discount in filter.Entities) discount.HasPlans = withPlans.Contains(discount.Id);
        }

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
        var valid = await discountRepository.GetValidAsync(DateTime.Now);
        var found = valid.Where(d => string.Equals(d.Code, code?.Trim(), StringComparison.OrdinalIgnoreCase)
                                     && (d.DiscountUserMappings.Count == 0 || d.DiscountUserMappings.Any(m => m.UserId == userId)))
            .Select(d => new DiscountViewModel { Id = d.Id, Title = d.Title, Code = d.Code, Percent = d.Percent, Amount = d.Amount })
            .ToList();
        return found.Count == 0 ? Result.Failure<List<DiscountViewModel>>(ErrorMessages.NotFoundError) : found;
    }

    public async Task<bool> TryConsumeUsageAsync(int discountId) => await discountRepository.TryConsumeUsageAsync(discountId);

    public async Task<Result<DiscountCalculationViewModel>> CalculateAsync(int planItemId, int userId, string? discountCode)
    {
        var item = await planItemRepository.FirstOrDefaultAsync(x => x.Id == planItemId && !x.IsDeleted, null, default, "Plan");
        if (item is null || item.Plan.IsFree || item.Price <= 0)
            return Result.Failure<DiscountCalculationViewModel>(ErrorMessages.NotFoundError);

        var price = (decimal)item.Price;
        var result = new DiscountCalculationViewModel { PlanPrice = price };
        var now = DateTime.Now;
        var valid = await discountRepository.GetValidAsync(now);

        // code-less discounts apply on their own; the best one wins
        foreach (var d in valid.Where(d => string.IsNullOrWhiteSpace(d.Code) && AppliesTo(d, item.PlanId, item.Id, userId)))
        {
            var amount = ComputeAmount(d, price);
            if (amount > result.DiscountAmount)
                Apply(result, d, amount, DiscountType.PlanDiscount);
        }

        if (!string.IsNullOrWhiteSpace(discountCode))
        {
            var code = valid.FirstOrDefault(d => string.Equals(d.Code, discountCode.Trim(), StringComparison.OrdinalIgnoreCase));
            if (code is null || !AppliesTo(code, item.PlanId, item.Id, userId))
                return Result.Failure<DiscountCalculationViewModel>("کد تخفیف معتبر نیست یا برای این طرح و حساب قابل استفاده نیست.");

            var amount = ComputeAmount(code, price);
            if (amount > result.DiscountAmount)
                Apply(result, code, amount, DiscountType.DiscountCode);
        }

        return result;
    }

    public async Task<Dictionary<int, decimal>> AutomaticAmountsAsync(IReadOnlyCollection<(int PlanId, int ItemId, long Price)> items, int userId)
    {
        var automatic = (await discountRepository.GetValidAsync(DateTime.Now)).Where(d => string.IsNullOrWhiteSpace(d.Code)).ToList();
        return items.ToDictionary(i => i.ItemId, i => automatic
            .Where(d => AppliesTo(d, i.PlanId, i.ItemId, userId))
            .Select(d => ComputeAmount(d, i.Price))
            .DefaultIfEmpty(0)
            .Max());
    }

    // empty mapping list = the discount is open to everyone / every plan
    private static bool AppliesTo(Discount d, int planId, int planItemId, int userId) =>
        (d.DiscountUserMappings.Count == 0 || d.DiscountUserMappings.Any(m => m.UserId == userId)) &&
        (d.DiscountPlanMappings.Count == 0 || d.DiscountPlanMappings.Any(m => m.PlanId == planId)) &&
        (d.DiscountPlanItemMappings.Count == 0 || d.DiscountPlanItemMappings.Any(m => m.PlanItemId == planItemId));

    // a fixed amount beats a percentage when both are set, and a discount never exceeds the price
    private static decimal ComputeAmount(Discount d, decimal price)
    {
        var amount = d.Amount is > 0 ? (decimal)d.Amount.Value : d.Percent is > 0 ? Math.Round(price * d.Percent.Value / 100m, 0) : 0;
        return Math.Min(amount, price);
    }

    private static void Apply(DiscountCalculationViewModel model, Discount d, decimal amount, DiscountType type)
    {
        model.DiscountAmount = amount;
        model.DiscountId = d.Id;
        model.DiscountTitle = d.Title;
        model.DiscountType = type;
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

    public async Task<List<int>> GetPlanIdsAsync(int discountId)
    {
        if (discountId < 1) return [];

        return await discountPlanMappingsRepository
                   .GetAllAsync(s => s.PlanId, s => s.DiscountId == discountId && !s.Plan.IsDeleted)
               ?? [];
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

        await discountPlanMappingsRepository.ExecuteDeleteRange(s => s.DiscountId == model.DiscountId);

        var planIds = model.PlanIds?.ConvertStringToShortList();

        // items of a plan that is no longer selected cannot stay selected
        var keptPlanIds = planIds?.Select(p => (int)p).ToList() ?? [];
        await discountPlanItemMappingsRepository.ExecuteDeleteRange(s =>
            s.DiscountId == model.DiscountId && !keptPlanIds.Contains(s.PlanItem.PlanId));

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

        var planItemIds = model.PlanItemIds?.ConvertStringToShortList();

        // no items selected means every item of the selected plans; chosen items must belong to those plans
        if (planItemIds is { Count: > 0 })
        {
            var planIds = await GetPlanIdsAsync(model.DiscountId);
            if (planIds.Count == 0) return Result.Failure(PlanFirstMessage);

            var chosen = planItemIds.Select(i => (int)i).ToList();
            var valid = await planItemRepository.GetAllAsync(i => i.Id, i => chosen.Contains(i.Id) && planIds.Contains(i.PlanId));
            if (valid is null || valid.Count != chosen.Distinct().Count()) return Result.Failure(ErrorMessages.BadRequestError);
        }

        await discountPlanItemMappingsRepository.ExecuteDeleteRange(s => s.DiscountId == model.DiscountId);

        if (planItemIds is not null && planItemIds.Any())
        {
            var mappings = planItemIds.Select(s => new DiscountPlanItemMapping
            {
                DiscountId = model.DiscountId,
                PlanItemId = s
            }).ToList();
            await discountPlanItemMappingsRepository.InsertRangeAsync(mappings);
            await discountPlanItemMappingsRepository.SaveChangesAsync();
        }

        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    public async Task<bool> CheckIfDiscountHasCode(int discountid)
    {
        return await discountRepository.CheckIfDiscountHasCode(discountid);
    }
}