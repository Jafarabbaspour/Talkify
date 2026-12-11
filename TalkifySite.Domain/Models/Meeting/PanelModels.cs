using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Meeting;

/// <summary>A purchase (plan) or a wallet top-up. The amount is fixed when the order is created and never read back from the gateway's callback.</summary>
public class Contact : BaseEntity
{
    public int OwnerUserId { get; set; }
    public string Name { get; set; } = null!;
    public string? Email { get; set; }
    /// <summary>When it matches a registered user, the contact can be messaged and gets in-app invitations.</summary>
    public string? Mobile { get; set; }
    public ContactGroup Group { get; set; }
    public DateTime? LastInteractionAt { get; set; }

    public User.User OwnerUser { get; set; } = null!;
}

public class Notification : BaseEntity
{
    public int UserId { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = null!;
    public string? Body { get; set; }
    /// <summary>Relative site link only (never an external address).</summary>
    public string? Link { get; set; }
    public bool IsRead { get; set; }

    public User.User User { get; set; } = null!;
}

/// <summary>A one-to-one chat. LowUserId is always the smaller id so a pair has exactly one conversation.</summary>
public class Conversation : BaseEntity
{
    public int LowUserId { get; set; }
    public int HighUserId { get; set; }
    public DateTime LastMessageAt { get; set; }

    public User.User LowUser { get; set; } = null!;
    public User.User HighUser { get; set; } = null!;
    public ICollection<ConversationMessage> Messages { get; set; } = [];
}

public class ConversationMessage : BaseEntity
{
    public int ConversationId { get; set; }
    public int SenderUserId { get; set; }
    public string Text { get; set; } = null!;
    public DateTime? ReadAt { get; set; }

    public Conversation Conversation { get; set; } = null!;
}
