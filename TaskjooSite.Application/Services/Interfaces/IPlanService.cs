using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Client.Blog;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IPlanService
{
    Task<Result<AdminFilterPlansViewModel>> FilterAsync(AdminFilterPlansViewModel filter);
    Task<Result> CreateAsync(CreatePlanViewModel model);
    Task<Result<UpdatePlanViewModel>> FillModelForUpdateAsync(short id);
    Task<Result> UpdateAsync(UpdatePlanViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<PlanViewModel>>> GetBySlugAsync(string slug);
    Task<IEnumerable<ClientSidePlanViewModel>> ClientSidePlans();
    Task<IEnumerable<ClientSideMainPagePlanViewModel>> ClientSideMainPagePlans();
}