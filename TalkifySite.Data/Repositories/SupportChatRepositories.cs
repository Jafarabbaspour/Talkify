using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Support;
using TalkifySite.Domain.ViewModels.Support;
using Microsoft.EntityFrameworkCore;

namespace TalkifySite.Data.Repositories;

public class SupportConversationRepository(TalkifySiteDbContext context)
    : EfRepository<SupportConversation>(context), ISupportConversationRepository
{
    public Task<List<SupportConversationRow>> GetRowsAsync(
        DateTime? beforeAt,
        int? beforeId,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<SupportConversation>().Where(x => !x.IsDeleted && x.Messages.Any());

        if (beforeAt is not null && beforeId is not null)
            query = query.Where(x =>
                x.LastMessageAt < beforeAt || (x.LastMessageAt == beforeAt && x.Id < beforeId));

        return Rows(query.OrderByDescending(x => x.LastMessageAt).ThenByDescending(x => x.Id).Take(take))
            .ToListAsync(cancellationToken);
    }

    public Task<SupportConversationRow?> GetRowAsync(int conversationId, CancellationToken cancellationToken = default) =>
        Rows(Context.Set<SupportConversation>().Where(x => x.Id == conversationId && !x.IsDeleted && x.Messages.Any()))
            .FirstOrDefaultAsync(cancellationToken);

    private static IQueryable<SupportConversationRow> Rows(IQueryable<SupportConversation> query) =>
        query.AsNoTracking().Select(x => new SupportConversationRow
        {
            Id = x.Id,
            UserId = x.UserId,
            FirstName = x.User!.FirstName,
            LastName = x.User!.LastName,
            Mobile = x.User!.Mobile,
            CreatedDate = x.CreatedDate,
            LastMessageAt = x.LastMessageAt,
            LastText = x.Messages.OrderByDescending(m => m.Id).Select(m => m.Text).FirstOrDefault(),
            LastFileName = x.Messages.OrderByDescending(m => m.Id).Select(m => m.OriginalFileName).FirstOrDefault(),
            LastIsImage = x.Messages.OrderByDescending(m => m.Id).Select(m => m.IsImage).FirstOrDefault(),
            LastIsVoice = x.Messages.OrderByDescending(m => m.Id).Select(m => m.IsVoice).FirstOrDefault(),
            LastIsFromAdmin = x.Messages.OrderByDescending(m => m.Id).Select(m => m.IsFromAdmin).FirstOrDefault(),
            UnreadByAdmin = x.Messages.Count(m => !m.IsFromAdmin && m.ReadAt == null)
        });
}

public class SupportMessageRepository(TalkifySiteDbContext context)
    : EfRepository<SupportMessage>(context), ISupportMessageRepository
{
    public async Task<List<SupportMessage>> GetPageAsync(
        int conversationId,
        int? beforeId,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<SupportMessage>()
            .AsNoTracking()
            .Where(x => x.ConversationId == conversationId);

        if (beforeId is not null)
            query = query.Where(x => x.Id < beforeId);

        var newestFirst = await query
            .OrderByDescending(x => x.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        newestFirst.Reverse();
        return newestFirst;
    }

    public Task<int> MarkReadAsync(
        int conversationId,
        bool messagesFromAdmin,
        DateTime readAt,
        CancellationToken cancellationToken = default) =>
        Context.Set<SupportMessage>()
            .Where(x => x.ConversationId == conversationId && x.IsFromAdmin == messagesFromAdmin && x.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ReadAt, readAt), cancellationToken);
}
