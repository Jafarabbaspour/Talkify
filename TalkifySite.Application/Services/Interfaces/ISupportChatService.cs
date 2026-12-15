using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Support;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Application.Services.Interfaces;

/// <summary>
/// Live chat between a site visitor and the admins. Separate from ad chats (<see cref="IChatService"/>).
/// "Visitor" methods only ever reach the caller's own conversation.
/// "Admin" methods do not check the caller: the web layer must let only admins call them.
/// </summary>
public interface ISupportChatService
{
    /// <summary>
    /// The visitor's conversation, if any. A signed-in user without one takes over the anonymous
    /// conversation of the same browser, so history survives signing in.
    /// </summary>
    Task<int?> FindVisitorConversationIdAsync(SupportVisitor visitor, CancellationToken cancellationToken = default);

    Task<SupportVisitorStateViewModel> GetVisitorStateAsync(SupportVisitor visitor, CancellationToken cancellationToken = default);

    Task<SupportMessagesPageViewModel> GetVisitorMessagesAsync(SupportVisitor visitor, int? beforeId, CancellationToken cancellationToken = default);

    /// <summary>Creates the conversation with the first message.</summary>
    Task<Result<SupportMessageViewModel>> SendAsVisitorAsync(SupportVisitor visitor, string? text, IFormFile? file, CancellationToken cancellationToken = default);

    Task MarkReadByVisitorAsync(SupportVisitor visitor, CancellationToken cancellationToken = default);

    /// <summary>One page of conversations; pass the last row's time and id to get the next one.</summary>
    Task<SupportConversationListViewModel> GetConversationsAsync(DateTime? beforeAt, int? beforeId, CancellationToken cancellationToken = default);

    Task<SupportConversationItemViewModel?> GetConversationAsync(int conversationId, CancellationToken cancellationToken = default);

    Task<SupportMessagesPageViewModel> GetMessagesAsync(int conversationId, int? beforeId, CancellationToken cancellationToken = default);

    Task<Result<SupportMessageViewModel>> SendAsAdminAsync(int adminUserId, int conversationId, string? text, IFormFile? file, IFormFile? voice, int? voiceSeconds, CancellationToken cancellationToken = default);

    /// <summary>Changes the text of a message the same admin wrote. Voice messages and other people's messages cannot be edited.</summary>
    Task<Result<SupportMessageViewModel>> EditAsAdminAsync(int adminUserId, int messageId, string? text, CancellationToken cancellationToken = default);

    Task MarkReadByAdminAsync(int conversationId, CancellationToken cancellationToken = default);

    /// <summary>A message attachment, for admins and for the conversation's own visitor.</summary>
    Task<SupportFile?> GetFileAsync(int messageId, SupportVisitor visitor, bool isAdmin, CancellationToken cancellationToken = default);
}

/// <summary>Pushes support chat events to the conversation's visitor and to the admins (SignalR).</summary>
public interface ISupportChatNotifier
{
    Task PublishAsync(int conversationId, string eventName, object payload, bool adminsOnly = false);
}
