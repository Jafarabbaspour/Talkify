using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.PlanMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Models.Role;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;
using TalkifySite.Domain.ViewModels.PlanItem;

namespace TalkifySite.Application.Services.Implementations;

public class OptionOfSoftwareService(IOptionOfSoftwareRepository optionOfSoftwareRepository ,
    IPlanItemOptionOfSoftwareMappingRepository planItemOptionOfSoftwareMappingRepository,
    IPlanItemRepository planItemRepository) : IOptionOfSoftwareService
{
    public async Task<Result<AdminFilterOptionOfSoftwareViewModel>> FilterAsync(AdminFilterOptionOfSoftwareViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<OptionOfSoftware>();
        var orders = Filter.GenerateOrders<OptionOfSoftware>();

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

        await optionOfSoftwareRepository.FilterAsync(filter, conditions, x => x.MapToAdminOptionOfSoftwareViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(CreateOptionOfSoftwareViewModel model)
    {
        var OptionOfSoftware = model.MapToOptionOfSoftware();

        await optionOfSoftwareRepository.InsertAsync(OptionOfSoftware);
        await optionOfSoftwareRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<UpdateOptionOfSoftwareViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<UpdateOptionOfSoftwareViewModel>(ErrorMessages.BadRequestError);

        var OptionOfSoftware = await optionOfSoftwareRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (OptionOfSoftware is null)
            return Result.Failure<UpdateOptionOfSoftwareViewModel>(ErrorMessages.NotFoundError);

        return OptionOfSoftware.MapToAdminUpdateOptionOfSoftwareViewModel();
    }

    public async Task<Result> UpdateAsync(UpdateOptionOfSoftwareViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var OptionOfSoftware = await optionOfSoftwareRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (OptionOfSoftware is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        OptionOfSoftware.UpdateOptionOfSoftware(model);

        optionOfSoftwareRepository.Update(OptionOfSoftware);
        await optionOfSoftwareRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var OptionOfSoftware = await optionOfSoftwareRepository.GetByIdAsync(id);

        if (OptionOfSoftware is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = optionOfSoftwareRepository.SoftDeleteOrRecover(OptionOfSoftware);
        await optionOfSoftwareRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<List<OptionOfSoftwareViewModel>>> GetBySlugAsync(string slug)
    {
        throw new NotImplementedException();
    }

    public async Task<Dictionary<int, string>> GetOptionValuesAsync(int itemId) =>
        (await planItemOptionOfSoftwareMappingRepository
            .GetAllAsync(s => new { s.OptionId, s.Value }, s => s.PlanItemId == itemId && s.Value != null))
        .GroupBy(s => s.OptionId)
        .ToDictionary(g => g.Key, g => g.First().Value!);

    public async Task<string> GetOptionsIdsJoinByCommaAsync(int itemId)
    {
        if (itemId < 1) return string.Empty;

        var optionsIds = await planItemOptionOfSoftwareMappingRepository
            .GetAllAsync(s => s.OptionId, s => s.PlanItemId == itemId && !s.OptionOfSoftware.IsDeleted);

        if (optionsIds is null) return string.Empty;

        return string.Join(",", optionsIds);    
    }

    public async Task<Result> SetOptionToItemAsync(SetOptionToPlanItemViewModel model)
    {
        if (model.ItemId < 1) return Result.Failure(ErrorMessages.SomethingWentWrong);

        await planItemOptionOfSoftwareMappingRepository.ExecuteDeleteRange(s => s.PlanItemId == model.ItemId);

        var optionIds = model.PlanItemOptionIds?.ConvertStringToShortList();

        if (optionIds is not null && optionIds.Any())
        {
            var optionItemMappings = optionIds.Select(s => new PlanItemOptionOfSoftware
            {
                PlanItemId = model.ItemId,
                OptionId = s,
                Value = model.Values.GetValueOrDefault(s) is { } value && !string.IsNullOrWhiteSpace(value)
                    ? value.Trim()[..Math.Min(value.Trim().Length, 100)]
                    : null
            }).ToList();
            await planItemOptionOfSoftwareMappingRepository.InsertRangeAsync(optionItemMappings);
            await planItemOptionOfSoftwareMappingRepository.SaveChangesAsync();
        }
        return Result.Success(SuccessMessages.SuccessfullyDone);    
    }
}