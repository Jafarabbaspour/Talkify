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
    Task<Result> SetPlanToDiscountAsync(SetPlanToDiscountViewModel model);
    Task<string> GetPlanItemsIdsJoinByCommaAsync(int itemId);
    Task<Result> SetPlanItemToDiscountAsync(SetPlanItemToDiscountViewModel model);
    Task<bool> CheckIfDiscountHasCode(int itemId);
}