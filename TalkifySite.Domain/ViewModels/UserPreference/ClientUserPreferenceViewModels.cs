using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.User;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Client.UserPreference;

public static class UserPreferenceOptions
{
    public const string DefaultTimeZone = "Asia/Tehran";

    /// <summary>The time zones a user may pick (IANA id, label). Anything else is refused.</summary>
    public static readonly IReadOnlyList<(string Id, string Title)> TimeZones =
    [
        ("Asia/Tehran", "تهران (UTC+03:30)"),
        ("Asia/Dubai", "دبی (UTC+04:00)"),
        ("Europe/Istanbul", "استانبول (UTC+03:00)")
    ];
}

/// <summary>The whole settings page.</summary>
public class ClientSettingsViewModel
{
    public ClientGeneralPreferencesViewModel General { get; set; } = new();
    public ClientMeetingDefaultsViewModel Meeting { get; set; } = new();
}

/// <summary>The "ترجیحات" tab: time zone and notification channels.</summary>
public class ClientGeneralPreferencesViewModel
{
    [Display(Name = "منطقه زمانی")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(40, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string TimeZone { get; set; } = UserPreferenceOptions.DefaultTimeZone;

    public bool NotifyInviteEmail { get; set; } = true;
    public bool NotifyMeetingReminder { get; set; } = true;
    public bool NotifyNewMessage { get; set; } = true;
    public bool NotifyProductNews { get; set; }
}

/// <summary>The "تنظیمات جلسه" tab: defaults of a new meeting.</summary>
public class ClientMeetingDefaultsViewModel
{
    public bool JoinWithMicOn { get; set; }
    public bool JoinWithCameraOn { get; set; } = true;

    [Display(Name = "اشتراک صفحه")]
    public ScreenSharePolicy ScreenShare { get; set; } = ScreenSharePolicy.HostOnly;

    [Display(Name = "ضبط")]
    public RecordingMode Recording { get; set; } = RecordingMode.Manual;

    public bool WaitingRoom { get; set; } = true;
    public bool AllowChat { get; set; } = true;
}
