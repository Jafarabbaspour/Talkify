

using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.SmsProvider;

namespace TaskjooSite.Application.Services.Interfaces;

public interface ISmsProviderService
{
    Task<AdminFilterSmsProviderViewModel> FilterAsync(AdminFilterSmsProviderViewModel filter);

    Task<Result<AdminSideUpdateSmsProviderViewModel>> FillModelForEditAsync(byte id);

    Task<Result> UpdateProviderAsync(AdminSideUpdateSmsProviderViewModel model);
}