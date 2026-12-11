using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Interfaces;

public interface IFeatureService
{
    Task<Result<AdminFilterFeatureViewModel>> FilterAsync(AdminFilterFeatureViewModel filter);

    Task<Result> CreateAsync(CreateFeatureViewModel model);

    Task<Result<UpdateFeatureViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(UpdateFeatureViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);

    Task<List<FeatureViewModel>> GetAllForSiteAsync();
}