using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Discount;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Interfaces;

public interface IDiscountService
{
    Task<Result<AdminFilterDiscountViewModel>> FilterAsync(AdminFilterDiscountViewModel filter);

    Task<Result> CreateAsync(CreateDiscountViewModel model);

    Task<Result<UpdateDiscountViewModel>> FillModelForUpdateAsync(int id);

    Task<Result> UpdateAsync(UpdateDiscountViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<DiscountViewModel>>> GetByCodeAndUserIdAsync(string code , int userId);
    
    
    Task<string> GetUserIdsJoinByCommaAsync(int itemId);
    Task<Result> SetUserToDiscountAsync(SetUserToDiscountViewModel model);
    Task<string> GetPlannsIdsJoinByCommaAsync(int itemId);
    Task<List<int>> GetPlanIdsAsync(int discountId);
    Task<Result> SetPlanToDiscountAsync(SetPlanToDiscountViewModel model);
    Task<string> GetPlanItemsIdsJoinByCommaAsync(int itemId);
    Task<Result> SetPlanItemToDiscountAsync(SetPlanItemToDiscountViewModel model);
    Task<bool> CheckIfDiscountHasCode(int itemId);

    /// <summary>
    /// The one place that prices a plan item: the price comes from the database, the best code-less discount applies by itself,
    /// and an entered code is checked against date, uses left, plan, plan item and user. The code and the automatic discount never
    /// add up: the bigger one wins.
    /// </summary>
    Task<Result<DiscountCalculationViewModel>> CalculateAsync(int planItemId, int userId, string? discountCode);

    /// <summary>Takes one use of a discount; false when none is left.</summary>
    Task<bool> TryConsumeUsageAsync(int discountId);
    /// <summary>What the code-less discounts take off each item, for price cards. Keyed by plan item id.</summary>
    Task<Dictionary<int, decimal>> AutomaticAmountsAsync(IReadOnlyCollection<(int PlanId, int ItemId, long Price)> items, int userId);
}