using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IPlanItemService
{
    Task<Result<AdminFilterPlanItemViewModel>> FilterAsync(AdminFilterPlanItemViewModel filter);
    Task<Result<AdminFilterPlanItemViewModel>> FilterModalAsync(AdminFilterPlanItemViewModel filter);

    Task<Result> CreateAsync(CreatePlanItemViewModel model);

    Task<Result<UpdatePlanItemViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(UpdatePlanItemViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<PlanItemViewModel>>> GetBySlugAsync(string slug);
}