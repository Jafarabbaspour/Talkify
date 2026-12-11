using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Interfaces;

public interface IMessageService
{
    Task<List<ConversationItemViewModel>> ListAsync(int userId);
    /// <summary>Opens a thread (and marks the other person's messages read). Null when the other user does not exist.</summary>
    Task<ChatThreadViewModel?> OpenAsync(int userId, int otherUserId);
    /// <summary>Messages newer than afterId, for the polling chat window.</summary>
    Task<List<ChatMessageViewModel>> NewSinceAsync(int userId, int otherUserId, int afterId);
    Task<Result<ChatMessageViewModel>> SendAsync(int userId, int otherUserId, string text);
    /// <summary>The registered user behind a contact (same mobile), so the contact page can open a chat.</summary>
    Task<int?> FindUserIdByContactAsync(int userId, int contactId);
    Task<int> UnreadCountAsync(int userId);
}
