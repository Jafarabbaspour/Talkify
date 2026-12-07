using TaskjooSite.Domain.ViewModels.Client.SocialNetwork;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.SocialNetwork;

namespace TaskjooSite.Application.Services.Interfaces;

public interface ISocialMediaService
{
    Task<AdminFilterSocialMediaViewModel> FilterAsync(AdminFilterSocialMediaViewModel filter);

    Task<Result> CreateAsync(AdminCreateSocialMediaViewModel model);

    Task<Result<AdminSocialMediaUpdateViewModel>> FillModelForUpdateAsync(byte id);

    Task<Result> UpdateAsync(AdminSocialMediaUpdateViewModel model);

    Task<Result> DeleteAsync(byte id);

    Task<Result<List<ClientSocialMediaViewModel>>> GetAllAsync();
}