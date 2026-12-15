using System.Security.Cryptography;
using System.Text;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Tools;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Support;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace TalkifySite.Application.Services.Implementations;

public class SupportChatService(
    ISupportConversationRepository conversationRepository,
    ISupportMessageRepository messageRepository,
    IAdminNotificationService adminNotificationService,
    ISupportChatNotifier notifier)
    : ISupportChatService
{
    public const int ConversationPageSize = 15;
    public const long MaxFileBytes = 10 * 1024 * 1024;
    private const int MessagePageSize = 30;
    private const int PreviewLength = 80;

    // images go through PrivateImageStore; these are stored as they are and only ever downloaded
    private static readonly string[] AllowedFileExtensions =
        [".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt", ".zip", ".rar"];

    // outside wwwroot: attachments are served only through the access-checked download action
    private static string FileFolder => Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "support-chat");

    #region Visitor

    public async Task<int?> FindVisitorConversationIdAsync(
        SupportVisitor visitor,
        CancellationToken cancellationToken = default) =>
        (await FindVisitorConversationAsync(visitor, cancellationToken))?.Id;

    public async Task<SupportVisitorStateViewModel> GetVisitorStateAsync(
        SupportVisitor visitor,
        CancellationToken cancellationToken = default)
    {
        var id = await FindVisitorConversationIdAsync(visitor, cancellationToken);

        return new SupportVisitorStateViewModel
        {
            ConversationId = id,
            Unread = id is null
                ? 0
                : await messageRepository.CountAsync(
                    x => x.ConversationId == id && x.IsFromAdmin && x.ReadAt == null, cancellationToken)
        };
    }

    public async Task<SupportMessagesPageViewModel> GetVisitorMessagesAsync(
        SupportVisitor visitor,
        int? beforeId,
        CancellationToken cancellationToken = default)
    {
        var id = await FindVisitorConversationIdAsync(visitor, cancellationToken);
        if (id is null)
            return new SupportMessagesPageViewModel();

        var page = await GetMessagesAsync(id.Value, beforeId, cancellationToken);
        // the visitor must not learn whether support has read their messages
        foreach (var message in page.Messages.Where(x => !x.FromAdmin))
            message.ReadAt = null;

        return page;
    }

    public Task<Result<SupportMessageViewModel>> SendAsVisitorAsync(
        SupportVisitor visitor,
        string? text,
        IFormFile? file,
        CancellationToken cancellationToken = default)
    {
        // one message at a time per visitor, so a double send cannot open two conversations
        var owner = visitor.UserId?.ToString() ?? (string.IsNullOrEmpty(visitor.Token) ? "none" : Hash(visitor.Token));
        return conversationRepository.RunExclusiveAsync($"support-{owner}", () => SendAsVisitorAsyncLocked(visitor, text, file, cancellationToken), r => r.IsSuccess);
    }

    private async Task<Result<SupportMessageViewModel>> SendAsVisitorAsyncLocked(
        SupportVisitor visitor,
        string? text,
        IFormFile? file,
        CancellationToken cancellationToken = default)
    {
        if (visitor.UserId is null && string.IsNullOrEmpty(visitor.Token))
            return Result.Failure<SupportMessageViewModel>("امکان ارسال پیام وجود ندارد؛ صفحه را دوباره بارگذاری کنید.");

        var conversation = await FindVisitorConversationAsync(visitor, cancellationToken);
        var isNew = conversation is null;
        conversation ??= new SupportConversation
        {
            UserId = visitor.UserId,
            VisitorKeyHash = visitor.UserId is null ? Hash(visitor.Token!) : null
        };

        var sent = await SaveMessageAsync(conversation, isNew, false, visitor.UserId, text, file, null, null, cancellationToken);
        if (sent.IsFailure)
            return Result.Failure<SupportMessageViewModel>(sent.Message);

        var message = sent.Value;

        await adminNotificationService.SupportMessageReceivedAsync(
            message.ConversationId,
            message.Id,
            conversation.UserId,
            Preview(message.Text, message.OriginalFileName, message.IsImage, message.IsVoice));

        return await PublishCreatedAsync(message);
    }

    public async Task MarkReadByVisitorAsync(SupportVisitor visitor, CancellationToken cancellationToken = default)
    {
        var id = await FindVisitorConversationIdAsync(visitor, cancellationToken);
        if (id is not null)
            await MarkReadAsync(id.Value, byAdmin: false, cancellationToken);
    }

    #endregion

    #region Admin

    public async Task<SupportConversationListViewModel> GetConversationsAsync(
        DateTime? beforeAt,
        int? beforeId,
        CancellationToken cancellationToken = default)
    {
        // one extra row tells whether another page exists
        var rows = await conversationRepository.GetRowsAsync(
            beforeAt, beforeId, ConversationPageSize + 1, cancellationToken);

        return new SupportConversationListViewModel
        {
            Items = rows.Take(ConversationPageSize).Select(ToItem).ToList(),
            HasMore = rows.Count > ConversationPageSize
        };
    }

    public async Task<SupportConversationItemViewModel?> GetConversationAsync(
        int conversationId,
        CancellationToken cancellationToken = default)
    {
        var row = await conversationRepository.GetRowAsync(conversationId, cancellationToken);
        return row is null ? null : ToItem(row);
    }

    public async Task<SupportMessagesPageViewModel> GetMessagesAsync(
        int conversationId,
        int? beforeId,
        CancellationToken cancellationToken = default)
    {
        var messages = await messageRepository.GetPageAsync(
            conversationId, beforeId, MessagePageSize + 1, cancellationToken);
        var hasMore = messages.Count > MessagePageSize;
        if (hasMore)
            messages.RemoveAt(0);

        return new SupportMessagesPageViewModel
        {
            Messages = messages.Select(ToMessage).ToList(),
            HasMore = hasMore
        };
    }

    public async Task<Result<SupportMessageViewModel>> SendAsAdminAsync(
        int adminUserId,
        int conversationId,
        string? text,
        IFormFile? file,
        IFormFile? voice,
        int? voiceSeconds,
        CancellationToken cancellationToken = default)
    {
        var conversation = await conversationRepository.FirstOrDefaultAsync(
            x => x.Id == conversationId && !x.IsDeleted, cancellationToken: cancellationToken);
        if (conversation is null)
            return Result.Failure<SupportMessageViewModel>("گفت‌وگو پیدا نشد.");

        var sent = await SaveMessageAsync(conversation, false, true, adminUserId, text, file, voice, voiceSeconds, cancellationToken);

        return sent.IsFailure
            ? Result.Failure<SupportMessageViewModel>(sent.Message)
            : await PublishCreatedAsync(sent.Value);
    }

    public async Task<Result<SupportMessageViewModel>> EditAsAdminAsync(
        int adminUserId,
        int messageId,
        string? text,
        CancellationToken cancellationToken = default)
    {
        var message = await messageRepository.FirstOrDefaultAsync(
            x => x.Id == messageId && !x.IsDeleted, cancellationToken: cancellationToken);
        if (message is null)
            return Result.Failure<SupportMessageViewModel>("پیام پیدا نشد.");

        // an admin edits only what they wrote themselves, and only text
        if (!message.IsFromAdmin || message.SenderUserId != adminUserId || message.IsVoice)
            return Result.Failure<SupportMessageViewModel>("این پیام قابل ویرایش نیست.");

        text = text?.Replace("\r\n", "\n").Trim();
        if (string.IsNullOrEmpty(text))
            return Result.Failure<SupportMessageViewModel>("متن پیام خالی است.");

        if (text.Length > SupportMessage.TextMaxLength)
            return Result.Failure<SupportMessageViewModel>($"پیام حداکثر {SupportMessage.TextMaxLength} نویسه می‌تواند باشد.");

        if (text == message.Text)
            return Result.Success(ToMessage(message));

        message.Text = text;
        message.EditedAt = DateTime.Now;
        messageRepository.Update(message);
        await messageRepository.SaveChangesAsync(cancellationToken);

        var model = ToMessage(message);
        await notifier.PublishAsync(message.ConversationId, "supportMessageEdited",
            new { conversationId = message.ConversationId, message = model });
        return Result.Success(model);
    }

    public async Task MarkReadByAdminAsync(int conversationId, CancellationToken cancellationToken = default)
    {
        await MarkReadAsync(conversationId, byAdmin: true, cancellationToken);
        // also when nothing changed: a notification can arrive after its message was already read
        await adminNotificationService.SupportConversationReadAsync(conversationId);
    }

    #endregion

    public async Task<SupportFile?> GetFileAsync(
        int messageId,
        SupportVisitor visitor,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var message = await messageRepository.GetByIdAsync(messageId, cancellationToken);
        if (message?.StoredFileName is null || message.IsDeleted)
            return null;

        if (!isAdmin && await FindVisitorConversationIdAsync(visitor, cancellationToken) != message.ConversationId)
            return null;

        var path = message.IsVoice ? VoiceStore.PathOf(message.StoredFileName) : Path.Combine(FileFolder, Path.GetFileName(message.StoredFileName));
        return File.Exists(path)
            ? new SupportFile(path, message.OriginalFileName ?? message.StoredFileName, message.IsImage,
                message.IsVoice ? VoiceStore.ContentTypeOf(path) : null)
            : null;
    }

    #region Helpers

    private async Task<SupportConversation?> FindVisitorConversationAsync(
        SupportVisitor visitor,
        CancellationToken cancellationToken)
    {
        if (visitor.UserId is { } userId)
        {
            var own = await conversationRepository.FirstOrDefaultAsync(
                x => x.UserId == userId && !x.IsDeleted, cancellationToken: cancellationToken);
            if (own is not null)
                return own;
        }

        if (string.IsNullOrEmpty(visitor.Token))
            return null;

        var hash = Hash(visitor.Token);
        var anonymous = await conversationRepository.FirstOrDefaultAsync(
            x => x.VisitorKeyHash == hash && x.UserId == null && !x.IsDeleted, cancellationToken: cancellationToken);

        if (anonymous is null || visitor.UserId is null)
            return anonymous;

        // from now on only the account reaches it, so signing out does not leave it open in the browser
        anonymous.UserId = visitor.UserId;
        anonymous.VisitorKeyHash = null;
        conversationRepository.Update(anonymous);
        await conversationRepository.SaveChangesAsync(cancellationToken);

        return anonymous;
    }

    private async Task<Result<SupportMessage>> SaveMessageAsync(
        SupportConversation conversation,
        bool isNewConversation,
        bool fromAdmin,
        int? senderUserId,
        string? text,
        IFormFile? file,
        IFormFile? voice,
        int? voiceSeconds,
        CancellationToken cancellationToken)
    {
        text = text?.Replace("\r\n", "\n").Trim();
        if (string.IsNullOrEmpty(text))
            text = null;

        if (text is null && file is null && voice is null)
            return Result.Failure<SupportMessage>("پیام خالی است.");

        // a voice message stands alone
        if (voice is not null && (text is not null || file is not null))
            return Result.Failure<SupportMessage>("پیام صوتی را جدا ارسال کنید.");

        if (text?.Length > SupportMessage.TextMaxLength)
            return Result.Failure<SupportMessage>($"پیام حداکثر {SupportMessage.TextMaxLength} نویسه می‌تواند باشد.");

        var now = DateTime.Now;
        var message = new SupportMessage
        {
            Conversation = conversation,
            IsFromAdmin = fromAdmin,
            SenderUserId = senderUserId,
            Text = text,
            CreatedDate = now
        };

        if (file is not null)
        {
            var attached = await AttachAsync(message, file, cancellationToken);
            if (attached.IsFailure)
                return Result.Failure<SupportMessage>(attached.Message);
        }

        if (voice is not null)
        {
            var saved = await VoiceStore.SaveAsync(voice, cancellationToken);
            if (saved.IsFailure)
                return Result.Failure<SupportMessage>(saved.Message);

            message.StoredFileName = saved.Value;
            message.OriginalFileName = "پیام صوتی";
            message.IsVoice = true;
            message.VoiceSeconds = VoiceStore.ClampSeconds(voiceSeconds);
            message.FileSize = voice.Length;
        }

        conversation.LastMessageAt = now;
        if (!isNewConversation)
            conversationRepository.Update(conversation);

        try
        {
            // a new conversation is saved together with its first message, so none is ever empty
            await messageRepository.InsertAsync(message, cancellationToken);
            await messageRepository.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            if (message.StoredFileName is not null)
                File.Delete(message.IsVoice ? VoiceStore.PathOf(message.StoredFileName) : Path.Combine(FileFolder, message.StoredFileName));

            // two first messages at once: the unique index kept one conversation
            if (isNewConversation && exception is DbUpdateException)
                return Result.Failure<SupportMessage>("ارسال پیام انجام نشد؛ دوباره تلاش کنید.");

            throw;
        }

        return message;
    }

    private static async Task<Result> AttachAsync(
        SupportMessage message,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var originalName = CleanFileName(file.FileName);
        var extension = Path.GetExtension(originalName).ToLowerInvariant();

        if (PrivateImageStore.AllowedExtensions.Contains(extension))
        {
            var saved = await PrivateImageStore.SaveAsWebpAsync(file, FileFolder, cancellationToken);
            if (saved.IsFailure)
                return Result.Failure(saved.Message);

            message.StoredFileName = saved.Value;
            message.OriginalFileName = Path.ChangeExtension(originalName, ".webp");
            message.IsImage = true;
            message.FileSize = new FileInfo(Path.Combine(FileFolder, saved.Value)).Length;
            return Result.Success();
        }

        if (!AllowedFileExtensions.Contains(extension))
            return Result.Failure("این نوع فایل قابل ارسال نیست (تصویر، PDF، Word، Excel، متن، ZIP یا RAR).");

        if (file.Length <= 0 || file.Length > MaxFileBytes)
            return Result.Failure("حجم فایل باید کمتر از ۱۰ مگابایت باشد.");

        Directory.CreateDirectory(FileFolder);
        var storedName = Guid.NewGuid().ToString("N") + extension;
        await using (var output = File.Create(Path.Combine(FileFolder, storedName)))
            await file.CopyToAsync(output, cancellationToken);

        message.StoredFileName = storedName;
        message.OriginalFileName = originalName;
        message.FileSize = file.Length;
        return Result.Success();
    }

    private static string CleanFileName(string fileName)
    {
        var name = new string(Path.GetFileName(fileName).Where(c => !char.IsControl(c)).ToArray()).Trim();
        var extension = Path.GetExtension(name);
        var stem = Path.GetFileNameWithoutExtension(name);
        // room left for ".webp", which replaces an image's extension
        var maxStem = Math.Max(0, SupportMessage.FileNameMaxLength - Math.Max(extension.Length, 5));

        return (stem.Length > maxStem ? stem[..maxStem] : stem) + extension;
    }

    private async Task<SupportMessageViewModel> PublishCreatedAsync(SupportMessage message)
    {
        var model = ToMessage(message);
        await notifier.PublishAsync(message.ConversationId, "supportMessage",
            new { conversationId = message.ConversationId, message = model });
        return model;
    }

    private async Task MarkReadAsync(int conversationId, bool byAdmin, CancellationToken cancellationToken)
    {
        var readAt = DateTime.Now;
        // reading marks the other side's messages
        var changed = await messageRepository.MarkReadAsync(conversationId, !byAdmin, readAt, cancellationToken);

        if (changed > 0)
            // that support read something is told to the admins only, never to the visitor
            await notifier.PublishAsync(conversationId, "supportRead", new { conversationId, byAdmin, readAt },
                adminsOnly: byAdmin);
    }

    private static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string Preview(string? text, string? fileName, bool isImage, bool isVoice = false)
    {
        var preview = !string.IsNullOrEmpty(text) ? text
            : isImage ? "📷 تصویر"
            : isVoice ? "🎤 پیام صوتی"
            : "📎 " + fileName;

        return preview.Length > PreviewLength ? preview[..PreviewLength] + "…" : preview;
    }

    private static SupportConversationItemViewModel ToItem(SupportConversationRow row)
    {
        var isGuest = row.UserId is null;
        var name = string.Join(' ', new[] { row.FirstName, row.LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));

        return new SupportConversationItemViewModel
        {
            Id = row.Id,
            Name = isGuest ? $"مهمان {row.Id}" : name.Length > 0 ? name : "کاربر تاکیفای",
            IsGuest = isGuest,
            Mobile = row.Mobile,
            Preview = Preview(row.LastText, row.LastFileName, row.LastIsImage, row.LastIsVoice),
            LastIsFromAdmin = row.LastIsFromAdmin,
            StartedAt = row.CreatedDate,
            LastMessageAt = row.LastMessageAt,
            UnreadCount = row.UnreadByAdmin
        };
    }

    private static SupportMessageViewModel ToMessage(SupportMessage message) => new()
    {
        Id = message.Id,
        ConversationId = message.ConversationId,
        FromAdmin = message.IsFromAdmin,
        Text = message.Text,
        FileUrl = message.StoredFileName is null ? null : $"/support-chat/file/{message.Id}",
        FileName = message.OriginalFileName,
        FileSize = message.FileSize,
        IsImage = message.IsImage,
        IsVoice = message.IsVoice,
        VoiceSeconds = message.VoiceSeconds,
        CreatedAt = message.CreatedDate,
        ReadAt = message.ReadAt,
        EditedAt = message.EditedAt
    };

    #endregion
}
