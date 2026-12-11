using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Meeting;

/// <summary>A permanent room with a fixed link (/r/{Slug}). Each time it is used it opens a normal Meeting.</summary>
public class Room : BaseEntity
{
    public int OwnerUserId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string Slug { get; set; } = null!;
    public int Capacity { get; set; }
    public RoomAccess Access { get; set; }
    public string? PasswordHash { get; set; }

    public User.User OwnerUser { get; set; } = null!;
}
