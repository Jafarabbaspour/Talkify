using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;
using TalkifySite.Domain.ViewModels.PlanItem;

namespace TalkifySite.Application.Services.Interfaces;

public interface IOptionOfSoftwareService
{
    Task<Result<AdminFilterOptionOfSoftwareViewModel>> FilterAsync(AdminFilterOptionOfSoftwareViewModel filter);

    Task<Result> CreateAsync(CreateOptionOfSoftwareViewModel model);

    Task<Result<UpdateOptionOfSoftwareViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(UpdateOptionOfSoftwareViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<OptionOfSoftwareViewModel>>> GetBySlugAsync(string slug);
    Task<string> GetOptionsIdsJoinByCommaAsync(int itemId);
    Task<Dictionary<int, string>> GetOptionValuesAsync(int itemId);
    Task<Result> SetOptionToItemAsync(SetOptionToPlanItemViewModel model);
}