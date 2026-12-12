using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Implementations;

public class MessageService(
    IConversationRepository conversations,
    IConversationMessageRepository messages,
    IContactRepository contacts,
    IUserRepository users) : IMessageService
{
    private static (int Low, int High) Pair(int a, int b) => a < b ? (a, b) : (b, a);

    private async Task<string> NameOfAsync(int userId)
    {
        var u = await users.GetByIdAsync(userId);
        var n = $"{u?.FirstName} {u?.LastName}".Trim();
        return n.Length > 0 ? n : u?.Mobile ?? "کاربر";
    }

    public async Task<List<ConversationItemViewModel>> ListAsync(int userId)
    {
        var mine = await conversations.GetAllAsync(x => (x.LowUserId == userId || x.HighUserId == userId) && !x.IsDeleted);
        var result = new List<ConversationItemViewModel>();
        foreach (var c in mine.OrderByDescending(x => x.LastMessageAt))
        {
            var other = c.LowUserId == userId ? c.HighUserId : c.LowUserId;
            var all = await messages.GetAllAsync(x => x.ConversationId == c.Id && !x.IsDeleted);
            var last = all.OrderByDescending(x => x.Id).FirstOrDefault();
            result.Add(new ConversationItemViewModel
            {
                OtherUserId = other, Name = await NameOfAsync(other), LastText = last?.Text ?? "", LastAt = c.LastMessageAt,
                Unread = all.Count(x => x.SenderUserId != userId && x.ReadAt == null)
            });
        }
        return result;
    }

    public async Task<ChatThreadViewModel?> OpenAsync(int userId, int otherUserId)
    {
        if (otherUserId == userId || await users.GetByIdAsync(otherUserId) is not { IsDeleted: false }) return null;
        var (low, high) = Pair(userId, otherUserId);
        var conv = await conversations.FirstOrDefaultAsync(x => x.LowUserId == low && x.HighUserId == high && !x.IsDeleted);
        var thread = new ChatThreadViewModel { OtherUserId = otherUserId, OtherName = await NameOfAsync(otherUserId) };
        if (conv is null) return thread;

        var all = (await messages.GetAllAsync(x => x.ConversationId == conv.Id && !x.IsDeleted)).OrderBy(x => x.Id).TakeLast(200).ToList();
        foreach (var m in all.Where(m => m.SenderUserId != userId && m.ReadAt == null)) m.ReadAt = DateTime.Now;
        await messages.SaveChangesAsync();
        thread.Messages = all.Select(m => Map(m, userId)).ToList();
        return thread;
    }

    public async Task<List<ChatMessageViewModel>> NewSinceAsync(int userId, int otherUserId, int afterId)
    {
        var (low, high) = Pair(userId, otherUserId);
        var conv = await conversations.FirstOrDefaultAsync(x => x.LowUserId == low && x.HighUserId == high && !x.IsDeleted);
        if (conv is null) return [];
        var fresh = (await messages.GetAllAsync(x => x.ConversationId == conv.Id && !x.IsDeleted && x.Id > afterId)).OrderBy(x => x.Id).ToList();
        foreach (var m in fresh.Where(m => m.SenderUserId != userId && m.ReadAt == null)) m.ReadAt = DateTime.Now;
        if (fresh.Count > 0) await messages.SaveChangesAsync();
        return fresh.Select(m => Map(m, userId)).ToList();
    }

    public Task<Result<ChatMessageViewModel>> SendAsync(int userId, int otherUserId, string text)
    {
        var (first, second) = Pair(userId, otherUserId);
        return messages.RunExclusiveAsync($"chat-{first}-{second}", () => SendLockedAsync(userId, otherUserId, text), r => r.IsSuccess);
    }

    private async Task<Result<ChatMessageViewModel>> SendLockedAsync(int userId, int otherUserId, string text)
    {
        text = (text ?? "").Trim();
        if (text.Length == 0) return Result.Failure<ChatMessageViewModel>("پیام خالی است.");
        if (text.Length > 1000) return Result.Failure<ChatMessageViewModel>("پیام حداکثر ۱۰۰۰ نویسه باشد.");
        if (otherUserId == userId || await users.GetByIdAsync(otherUserId) is not { IsDeleted: false })
            return Result.Failure<ChatMessageViewModel>("گیرنده پیدا نشد.");

        var (low, high) = Pair(userId, otherUserId);
        var conv = await conversations.FirstOrDefaultAsync(x => x.LowUserId == low && x.HighUserId == high && !x.IsDeleted);
        if (conv is null)
        {
            conv = new Conversation { LowUserId = low, HighUserId = high };
            await conversations.InsertAsync(conv);
        }
        conv.LastMessageAt = DateTime.Now;
        var msg = new ConversationMessage { Conversation = conv, SenderUserId = userId, Text = text };
        await messages.InsertAsync(msg);
        await messages.SaveChangesAsync();
        return Result.Success(Map(msg, userId));
    }

    public async Task<int?> FindUserIdByContactAsync(int userId, int contactId)
    {
        var c = await contacts.FirstOrDefaultAsync(x => x.Id == contactId && x.OwnerUserId == userId && !x.IsDeleted);
        if (c?.Mobile is null) return null;
        var u = await users.FirstOrDefaultAsync(x => x.Mobile == c.Mobile && !x.IsDeleted);
        return u?.Id;
    }

    public async Task<int> UnreadCountAsync(int userId)
    {
        var mine = await conversations.GetAllAsync(x => (x.LowUserId == userId || x.HighUserId == userId) && !x.IsDeleted);
        var ids = mine.Select(c => c.Id).ToList();
        return ids.Count == 0 ? 0 : await messages.CountAsync(x => ids.Contains(x.ConversationId) && x.SenderUserId != userId && x.ReadAt == null && !x.IsDeleted);
    }

    private static ChatMessageViewModel Map(ConversationMessage m, int me) => new() { Id = m.Id, Mine = m.SenderUserId == me, Text = m.Text, At = m.CreatedDate };
}
