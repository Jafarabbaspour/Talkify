using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Meeting;

public class Meeting : BaseEntity
{
    /// <summary>Unguessable join code, e.g. abc-defg-hij. Also the LiveKit room name.</summary>
    public string Code { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int HostUserId { get; set; }
    /// <summary>Set when this meeting is one session of a permanent room.</summary>
    public int? RoomId { get; set; }
    public MeetingType Type { get; set; }
    public MeetingStatus Status { get; set; }

    public DateTime StartAt { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    /// <summary>Hard stop set from the host's plan when the meeting goes live. Null = no limit.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Capped by the host's plan at creation time.</summary>
    public int MaxParticipants { get; set; }
    public string? PasswordHash { get; set; }
    /// <summary>The one-time webinar pass (UserPlan) paying for this session. Null = the host's subscription.</summary>
    public int? UserPlanId { get; set; }
    /// <summary>Cameras that may be on at once, set from the plan when the meeting goes live. 0 = unlimited.</summary>
    public int MaxCameras { get; set; }
    public bool WaitingRoom { get; set; }
    public bool AutoRecord { get; set; }
    /// <summary>Host closed the door: nobody new may join, people already admitted may reconnect.</summary>
    public bool IsLocked { get; set; }
    /// <summary>The host closed the chat for everybody but themselves.</summary>
    public bool ChatClosed { get; set; }
    /// <summary>The 15-minute reminder was already sent to the host.</summary>
    public bool ReminderSent { get; set; }

    public bool AllowMic { get; set; } = true;
    public bool AllowCamera { get; set; } = true;
    public bool AllowShare { get; set; }
    public bool AllowChat { get; set; } = true;

    #region Relations

    public User.User HostUser { get; set; } = null!;
    public ICollection<MeetingParticipant> Participants { get; set; } = [];

    #endregion
}
