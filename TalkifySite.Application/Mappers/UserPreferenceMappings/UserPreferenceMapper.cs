using TalkifySite.Domain.Models.User;
using TalkifySite.Domain.ViewModels.Client.UserPreference;

namespace TalkifySite.Application.Mappers.UserPreferenceMappings;

public static class UserPreferenceMapper
{
    #region Client

    /// <summary>A new row with the template's defaults.</summary>
    public static UserPreference MapToNewUserPreference(int userId)
    {
        var general = new ClientGeneralPreferencesViewModel();
        var meeting = new ClientMeetingDefaultsViewModel();
        var preference = new UserPreference { UserId = userId, TimeZone = general.TimeZone };
        preference.MapToUserPreference(general);
        preference.MapToUserPreference(meeting);
        return preference;
    }

    public static ClientSettingsViewModel MapToClientSettingsViewModel(this UserPreference model) =>
        new()
        {
            General = new ClientGeneralPreferencesViewModel
            {
                TimeZone = model.TimeZone,
                NotifyInviteEmail = model.NotifyInviteEmail,
                NotifyMeetingReminder = model.NotifyMeetingReminder,
                NotifyNewMessage = model.NotifyNewMessage,
                NotifyProductNews = model.NotifyProductNews
            },
            Meeting = new ClientMeetingDefaultsViewModel
            {
                JoinWithMicOn = model.JoinWithMicOn,
                JoinWithCameraOn = model.JoinWithCameraOn,
                ScreenShare = model.ScreenShare,
                Recording = model.Recording,
                WaitingRoom = model.WaitingRoom,
                AllowChat = model.AllowChat
            }
        };

    public static void MapToUserPreference(this UserPreference preference, ClientGeneralPreferencesViewModel model)
    {
        preference.TimeZone = model.TimeZone;
        preference.NotifyInviteEmail = model.NotifyInviteEmail;
        preference.NotifyMeetingReminder = model.NotifyMeetingReminder;
        preference.NotifyNewMessage = model.NotifyNewMessage;
        preference.NotifyProductNews = model.NotifyProductNews;
    }

    public static void MapToUserPreference(this UserPreference preference, ClientMeetingDefaultsViewModel model)
    {
        preference.JoinWithMicOn = model.JoinWithMicOn;
        preference.JoinWithCameraOn = model.JoinWithCameraOn;
        preference.ScreenShare = model.ScreenShare;
        preference.Recording = model.Recording;
        preference.WaitingRoom = model.WaitingRoom;
        preference.AllowChat = model.AllowChat;
    }

    #endregion
}
