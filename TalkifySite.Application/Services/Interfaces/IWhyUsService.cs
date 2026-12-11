using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Interfaces;

public interface IWhyUsService
{
    Task<Result<AdminFilterWhyUsViewModel>> FilterAsync(AdminFilterWhyUsViewModel filter);

    Task<Result> CreateAsync(CreateWhyUsViewModel model);

    Task<Result<UpdateWhyUsViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(UpdateWhyUsViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<WhyUsViewModel>>> GetBySlugAsync(string slug);

    Task<List<WhyUsViewModel>> GetAllForSiteAsync();
}