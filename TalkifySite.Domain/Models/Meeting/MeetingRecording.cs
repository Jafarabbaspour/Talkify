using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Meeting;

/// <summary>A recording made in the host's browser and uploaded in chunks. The file lives outside wwwroot and is served only to its owner.</summary>
public class MeetingRecording : BaseEntity
{
    public int MeetingId { get; set; }
    public int OwnerUserId { get; set; }
    public string Title { get; set; } = null!;
    /// <summary>Server-generated name inside the owner's folder, never user input.</summary>
    public string FileName { get; set; } = null!;
    public long SizeBytes { get; set; }
    public int DurationSeconds { get; set; }
    public RecordingStatus Status { get; set; }

    public Meeting Meeting { get; set; } = null!;
    public User.User OwnerUser { get; set; } = null!;
}
