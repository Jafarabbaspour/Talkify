using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Client.Blog;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Interfaces;

public interface IPlanService
{
    Task<Result<AdminFilterPlansViewModel>> FilterAsync(AdminFilterPlansViewModel filter);
    Task<Result> CreateAsync(CreatePlanViewModel model);
    Task<Result<UpdatePlanViewModel>> FillModelForUpdateAsync(short id);
    Task<Result> UpdateAsync(UpdatePlanViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<PlanViewModel>>> GetBySlugAsync(string slug);
    Task<IEnumerable<ClientSidePlanViewModel>> ClientSidePlans(int userId = 0);
}