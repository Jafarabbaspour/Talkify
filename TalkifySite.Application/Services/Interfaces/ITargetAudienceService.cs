using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Interfaces;

public interface ITargetAudienceService
{
    Task<Result<AdminFilterTargetAudienceViewModel>> FilterAsync(AdminFilterTargetAudienceViewModel filter);

    Task<Result> CreateAsync(CreateTargetAudienceViewModel model);

    Task<Result<UpdateTargetAudienceViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(UpdateTargetAudienceViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<TargetAudienceViewModel>>> GetBySlugAsync(string slug);

    Task<List<TargetAudienceViewModel>> GetAllForSiteAsync();
}