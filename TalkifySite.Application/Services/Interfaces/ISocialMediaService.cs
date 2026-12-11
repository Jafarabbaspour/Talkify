using TalkifySite.Domain.ViewModels.Client.SocialNetwork;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.SocialNetwork;

namespace TalkifySite.Application.Services.Interfaces;

public interface ISocialMediaService
{
    Task<AdminFilterSocialMediaViewModel> FilterAsync(AdminFilterSocialMediaViewModel filter);

    Task<Result> CreateAsync(AdminCreateSocialMediaViewModel model);

    Task<Result<AdminSocialMediaUpdateViewModel>> FillModelForUpdateAsync(byte id);

    Task<Result> UpdateAsync(AdminSocialMediaUpdateViewModel model);

    Task<Result> DeleteAsync(byte id);

    Task<Result<List<ClientSocialMediaViewModel>>> GetAllAsync();
}