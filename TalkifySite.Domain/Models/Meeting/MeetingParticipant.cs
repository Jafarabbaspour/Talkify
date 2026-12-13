using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Meeting;

/// <summary>One person's visit to a meeting. Also the server-side state of the waiting room.</summary>
public class MeetingParticipant : BaseEntity
{
    public int MeetingId { get; set; }
    public int? UserId { get; set; }
    public string DisplayName { get; set; } = null!;
    /// <summary>Secret kept in an HttpOnly cookie. Never shown to anyone else; the LiveKit identity is "p{Id}" instead.</summary>
    public Guid Key { get; set; }
    public bool IsHost { get; set; }
    /// <summary>The host closed the chat for this one person.</summary>
    public bool ChatBlocked { get; set; }
    /// <summary>Webinar only: the host let this attendee use their microphone and camera.</summary>
    public bool CanSpeak { get; set; }
    public ParticipantStatus Status { get; set; }
    public DateTime? JoinedAt { get; set; }
    public DateTime? LeftAt { get; set; }

    public Meeting Meeting { get; set; } = null!;
}
