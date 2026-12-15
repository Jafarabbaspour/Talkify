namespace TalkifySite.Domain.ViewModels.Support;

/// <summary>
/// Who is on the user side of a support chat: a signed-in user, an anonymous visitor
/// (token from the HttpOnly cookie), or both right after signing in.
/// </summary>
public sealed record SupportVisitor(int? UserId, string? Token);

public sealed class SupportMessageViewModel
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public bool FromAdmin { get; set; }
    public string? Text { get; set; }
    public string? FileUrl { get; set; }
    public string? FileName { get; set; }
    public long FileSize { get; set; }
    public bool IsImage { get; set; }
    public bool IsVoice { get; set; }
    public int? VoiceSeconds { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime? EditedAt { get; set; }
}

/// <summary>One page of messages, oldest first.</summary>
public sealed class SupportMessagesPageViewModel
{
    public List<SupportMessageViewModel> Messages { get; set; } = [];
    public bool HasMore { get; set; }
}

public sealed class SupportVisitorStateViewModel
{
    public int? ConversationId { get; set; }
    public int Unread { get; set; }
}

/// <summary>Raw data of one admin list row.</summary>
public sealed class SupportConversationRow
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Mobile { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime LastMessageAt { get; set; }
    public string? LastText { get; set; }
    public string? LastFileName { get; set; }
    public bool LastIsImage { get; set; }
    public bool LastIsVoice { get; set; }
    public bool LastIsFromAdmin { get; set; }
    public int UnreadByAdmin { get; set; }
}

public sealed class SupportConversationItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsGuest { get; set; }
    public string? Mobile { get; set; }
    public string Preview { get; set; } = "";
    public bool LastIsFromAdmin { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime LastMessageAt { get; set; }
    public int UnreadCount { get; set; }
}

public sealed class SupportConversationListViewModel
{
    /// <summary>Newest activity first.</summary>
    public List<SupportConversationItemViewModel> Items { get; set; } = [];

    public bool HasMore { get; set; }
}

public sealed record SupportFile(string Path, string DownloadName, bool IsImage, string? VoiceContentType = null);
