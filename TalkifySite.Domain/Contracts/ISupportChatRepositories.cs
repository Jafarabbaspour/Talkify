using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Support;
using TalkifySite.Domain.ViewModels.Support;

namespace TalkifySite.Domain.Contracts;

public interface ISupportConversationRepository : IEfRepository<SupportConversation>
{
    /// <summary>
    /// Up to <paramref name="take"/> rows, newest activity first, after the (<paramref name="beforeAt"/>,
    /// <paramref name="beforeId"/>) cursor. A cursor, not an offset: new messages reorder the list.
    /// </summary>
    Task<List<SupportConversationRow>> GetRowsAsync(
        DateTime? beforeAt,
        int? beforeId,
        int take,
        CancellationToken cancellationToken = default);

    Task<SupportConversationRow?> GetRowAsync(int conversationId, CancellationToken cancellationToken = default);
}

public interface ISupportMessageRepository : IEfRepository<SupportMessage>
{
    /// <summary>Up to <paramref name="take"/> messages older than <paramref name="beforeId"/>, oldest first.</summary>
    Task<List<SupportMessage>> GetPageAsync(
        int conversationId,
        int? beforeId,
        int take,
        CancellationToken cancellationToken = default);

    /// <summary>Marks one side's unread messages as read; returns how many changed.</summary>
    Task<int> MarkReadAsync(
        int conversationId,
        bool messagesFromAdmin,
        DateTime readAt,
        CancellationToken cancellationToken = default);
}
