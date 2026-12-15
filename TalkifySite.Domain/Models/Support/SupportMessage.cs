using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Support;

/// <summary>One support message: text, an attachment, or both.</summary>
public sealed class SupportMessage : BaseEntity
{
    public const int TextMaxLength = 2000;
    public const int FileNameMaxLength = 200;

    public int ConversationId { get; set; }

    public bool IsFromAdmin { get; set; }

    /// <summary>The admin or signed-in user who wrote it; null for an anonymous visitor.</summary>
    public int? SenderUserId { get; set; }

    public string? Text { get; set; }

    /// <summary>Random file name in the private support folder (not under wwwroot).</summary>
    public string? StoredFileName { get; set; }

    public string? OriginalFileName { get; set; }
    public bool IsImage { get; set; }

    /// <summary>A recorded voice message (admin side only); the file is in <see cref="StoredFileName"/>.</summary>
    public bool IsVoice { get; set; }

    public int? VoiceSeconds { get; set; }
    public long FileSize { get; set; }

    /// <summary>When an admin last changed the text; null if never edited.</summary>
    public DateTime? EditedAt { get; set; }

    /// <summary>When the other side read it.</summary>
    public DateTime? ReadAt { get; set; }

    public SupportConversation Conversation { get; set; } = null!;
    public User.User? SenderUser { get; set; }
}
