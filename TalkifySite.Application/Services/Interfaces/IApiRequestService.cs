using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Api;

namespace TalkifySite.Application.Services.Interfaces;

public interface IApiRequestService
{
    Task<Result> CreateAsync(ClientApiRequestViewModel model, int? userId);
    Task<Result<AdminFilterApiRequestViewModel>> FilterAsync(AdminFilterApiRequestViewModel filter);
    Task<Result<AdminApiSmsViewModel>> FillSmsAsync(int id);
    Task<Result<AdminApiNoteViewModel>> FillNoteAsync(int id);
    Task<Result> SendSmsAsync(AdminApiSmsViewModel model);
    Task<Result> SaveNoteAsync(AdminApiNoteViewModel model, int adminId);
}
