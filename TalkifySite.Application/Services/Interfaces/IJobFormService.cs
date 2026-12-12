using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Job;
using TalkifySite.Domain.ViewModels.Client.Job;

namespace TalkifySite.Application.Services.Interfaces;

public interface IJobFormService
{
    /// <summary>Saves an application for an open job.</summary>
    Task<Result> FillJobFormAsync(string slug, ClientFillJobFormViewModel model);
    Task<Result<AdminFilterJobFormsViewModel>> FilterJobForm(AdminFilterJobFormsViewModel filter);
    Task<Result> DeleteOrRecoverAsync(int id);
}
