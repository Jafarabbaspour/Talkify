using TalkifySite.Application.Mappers.UserPreferenceMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.User;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Client.UserPreference;

namespace TalkifySite.Application.Services.Implementations;

public class UserPreferenceService(IUserPreferenceRepository userPreferenceRepository, IUserRepository userRepository)
    : IUserPreferenceService
{
    #region Client

    public async Task<ClientSettingsViewModel> GetAsync(int userId)
    {
        var preference = await userPreferenceRepository.FirstOrDefaultAsync(x => x.UserId == userId && !x.IsDeleted);
        return preference?.MapToClientSettingsViewModel() ?? new ClientSettingsViewModel();
    }

    public async Task<Result> SaveGeneralAsync(int userId, ClientGeneralPreferencesViewModel model)
    {
        if (model is null || UserPreferenceOptions.TimeZones.All(x => x.Id != model.TimeZone))
            return Result.Failure(ErrorMessages.BadRequestError);

        var preference = await GetOrCreateAsync(userId);
        if (preference is null)
            return Result.Failure(ErrorMessages.UserNotFoundError);

        preference.MapToUserPreference(model);
        await SaveAsync(preference);
        return Result.Success("ترجیحات ذخیره شد.");
    }

    public async Task<Result> SaveMeetingDefaultsAsync(int userId, ClientMeetingDefaultsViewModel model)
    {
        if (model is null || !Enum.IsDefined(model.ScreenShare) || !Enum.IsDefined(model.Recording))
            return Result.Failure(ErrorMessages.BadRequestError);

        var preference = await GetOrCreateAsync(userId);
        if (preference is null)
            return Result.Failure(ErrorMessages.UserNotFoundError);

        preference.MapToUserPreference(model);
        await SaveAsync(preference);
        return Result.Success("پیش‌فرض‌های جلسه ذخیره شد.");
    }

    #endregion

    #region Helpers

    private async Task<UserPreference?> GetOrCreateAsync(int userId)
    {
        if (userId < 1)
            return null;

        var preference = await userPreferenceRepository.FirstOrDefaultAsync(x => x.UserId == userId);
        if (preference is not null)
        {
            // a soft-deleted row comes back: the unique index allows one row per user
            preference.IsDeleted = false;
            preference.DeletedDate = null;
            return preference;
        }

        if (!await userRepository.AnyAsync(x => x.Id == userId && !x.IsDeleted))
            return null;

        return UserPreferenceMapper.MapToNewUserPreference(userId);
    }

    private async Task SaveAsync(UserPreference preference)
    {
        if (preference.Id == 0)
            await userPreferenceRepository.InsertAsync(preference);
        else
            userPreferenceRepository.Update(preference);

        await userPreferenceRepository.SaveChangesAsync();
    }

    #endregion
}
