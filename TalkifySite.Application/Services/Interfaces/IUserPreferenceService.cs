using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Client.UserPreference;

namespace TalkifySite.Application.Services.Interfaces;

public interface IUserPreferenceService
{
    #region Client

    /// <summary>The user's settings; the defaults when nothing was saved yet.</summary>
    Task<ClientSettingsViewModel> GetAsync(int userId);

    Task<Result> SaveGeneralAsync(int userId, ClientGeneralPreferencesViewModel model);
    Task<Result> SaveMeetingDefaultsAsync(int userId, ClientMeetingDefaultsViewModel model);

    #endregion
}
