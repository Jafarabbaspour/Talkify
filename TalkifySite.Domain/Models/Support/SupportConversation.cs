using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Support;

/// <summary>
/// The one support chat of a person with the site's admins.
/// Owned by <see cref="UserId"/> when signed in, otherwise by <see cref="VisitorKeyHash"/>.
/// </summary>
public sealed class SupportConversation : BaseEntity
{
    public int? UserId { get; set; }

    /// <summary>
    /// SHA-256 (hex) of the random token in the visitor's HttpOnly cookie.
    /// Cleared when a signed-in user takes the conversation over.
    /// </summary>
    public string? VisitorKeyHash { get; set; }

    /// <summary>Time of the newest message; orders the admin list.</summary>
    public DateTime LastMessageAt { get; set; }

    public User.User? User { get; set; }
    public ICollection<SupportMessage> Messages { get; set; } = new List<SupportMessage>();
}
