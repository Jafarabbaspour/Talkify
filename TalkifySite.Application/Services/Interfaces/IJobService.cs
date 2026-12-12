using TalkifySite.Domain.ViewModels.Client.Job;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Job;

namespace TalkifySite.Application.Services.Interfaces;

public interface IJobService
{
    Task<List<TalkifySite.Domain.ViewModels.Client.Job.ClientJobViewModel>> GetOpenJobsAsync();
    Task<TalkifySite.Domain.ViewModels.Client.Job.ClientJobViewModel?> GetOpenJobAsync(string slug);

    #region Admin
    Task<Result<AdminFilterJobViewModel>> FilterAsync(AdminFilterJobViewModel filter);

    Task<Result> CreateAsync(AdminCreateJobViewModel model);
    
    Task<Result<AdminUpdateJobViewModel>> FillModelForUpdateAsync(int id);
    
    Task<Result> UpdateAsync(AdminUpdateJobViewModel model);
    
    Task<Result> DeleteOrRecoverAsync(int id);

    #endregion

    #region Client

    Task<Result<ClientFilterJobViewModel>> FilterAsync(ClientFilterJobViewModel filter);
    
    Task<Result<ClientJobDetailsViewModel>> GetBySlugAsync(string slug);

    Task<Result<string>> GetSlugByIdAsync(int id);

    Task<bool> IsActiveJobExistsAsync();  
    
    #endregion
}