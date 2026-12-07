using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IWhyUsService
{
    Task<Result<AdminFilterWhyUsViewModel>> FilterAsync(AdminFilterWhyUsViewModel filter);

    Task<Result> CreateAsync(CreateWhyUsViewModel model);

    Task<Result<UpdateWhyUsViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(UpdateWhyUsViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<WhyUsViewModel>>> GetBySlugAsync(string slug);
}