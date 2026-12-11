

using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.SmsProvider;

namespace TalkifySite.Application.Services.Interfaces;

public interface ISmsProviderService
{
    Task<AdminFilterSmsProviderViewModel> FilterAsync(AdminFilterSmsProviderViewModel filter);

    Task<Result<AdminSideUpdateSmsProviderViewModel>> FillModelForEditAsync(byte id);

    Task<Result> UpdateProviderAsync(AdminSideUpdateSmsProviderViewModel model);
}