using TaskjooSite.Domain.ViewModels.Client.Job;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.Job;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IJobFormService
{
    Task<Result> FillJobFormAsync(ClientFillJobFormViewModel filter);
    Task<Result<AdminFilterJobFormsViewModel>> FilterJobForm(AdminFilterJobFormsViewModel filter);

}