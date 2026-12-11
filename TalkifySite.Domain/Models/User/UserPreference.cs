using TalkifySite.Domain.Enums.User;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.User;

/// <summary>One row per user: notification channels and the defaults of a new meeting.</summary>
public sealed class UserPreference : BaseEntity
{
    #region Properties

    public int UserId { get; set; }

    /// <summary>IANA id, one of <c>UserPreferenceOptions.TimeZones</c>.</summary>
    public required string TimeZone { get; set; }

    public bool NotifyInviteEmail { get; set; }
    public bool NotifyMeetingReminder { get; set; }
    public bool NotifyNewMessage { get; set; }
    public bool NotifyProductNews { get; set; }

    public bool JoinWithMicOn { get; set; }
    public bool JoinWithCameraOn { get; set; }
    public ScreenSharePolicy ScreenShare { get; set; }
    public RecordingMode Recording { get; set; }
    public bool WaitingRoom { get; set; }
    public bool AllowChat { get; set; }

    #endregion

    #region Relations

    public User User { get; set; }

    #endregion
}
