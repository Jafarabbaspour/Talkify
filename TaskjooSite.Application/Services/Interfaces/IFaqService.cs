using TaskjooSite.Domain.ViewModels.Client.Faq;
using TaskjooSite.Domain.ViewModels.Client.Job;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.Faq;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IFaqService
{
    #region Admin

    Task<Result<AdminFilterFaqViewModel>> FilterAsync(AdminFilterFaqViewModel filter);
    Task<Result> CreateAsync(AdminCreateFaqViewModel model);
    Task<Result<AdminUpdateFaqViewModel>> FillModelForUpdateAsync(short id);
    Task<Result> UpdateAsync(AdminUpdateFaqViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);

    #endregion

    #region Client

    Task<Result<ClientFilterFaqViewModel>> FilterAsync(ClientFilterFaqViewModel filter);

    #endregion

}