using TalkifySite.Domain.ViewModels.Client.Job;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Job;

namespace TalkifySite.Application.Services.Interfaces;

public interface IJobFormService
{
    Task<Result> FillJobFormAsync(ClientFillJobFormViewModel filter);
    Task<Result<AdminFilterJobFormsViewModel>> FilterJobForm(AdminFilterJobFormsViewModel filter);

}