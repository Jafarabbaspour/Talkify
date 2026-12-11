using Microsoft.Extensions.Options;
using TalkifySite.Application.Options;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Implementations;

public class RecordingService(
    IMeetingRecordingRepository recordings,
    IMeetingRepository meetings,
    IMeetingService meetingService,
    IOptions<RecordingOptions> options) : IRecordingService
{
    private readonly RecordingOptions _o = options.Value;

    private string FolderOf(int userId) => Path.Combine(_o.Root, userId.ToString());

    public async Task<RecordingUsage> GetUsageAsync(int userId)
    {
        var limits = await meetingService.GetLimitsAsync(userId);
        var mine = await recordings.GetAllAsync(x => x.OwnerUserId == userId);
        return new RecordingUsage(mine.Sum(x => x.SizeBytes), limits.StorageMb, limits.PlanName);
    }

    public async Task<Result<int>> StartAsync(string code, int userId)
    {
        var m = await meetings.FirstOrDefaultAsync(x => x.Code == code && x.HostUserId == userId && x.Status == MeetingStatus.Live);
        if (m is null) return Result.Failure<int>("جلسه در حال برگزاری پیدا نشد.");

        var usage = await GetUsageAsync(userId);
        if (usage.QuotaMb == 0) return Result.Failure<int>("طرح شما ضبط جلسه ندارد. برای ضبط، طرح را ارتقا دهید.");
        if (usage.UsedBytes >= usage.QuotaBytes) return Result.Failure<int>("فضای ضبط طرح شما پر شده است. ضبط‌های قدیمی را حذف کنید.");

        var rec = new MeetingRecording
        {
            MeetingId = m.Id, OwnerUserId = userId, Title = m.Title,
            FileName = $"{Guid.NewGuid():N}.webm", Status = RecordingStatus.Recording
        };
        Directory.CreateDirectory(FolderOf(userId));
        await using (File.Create(Path.Combine(FolderOf(userId), rec.FileName))) { }
        await recordings.InsertAsync(rec);
        await recordings.SaveChangesAsync();
        return Result.Success(rec.Id);
    }

    public async Task<Result> AppendAsync(int userId, int id, long offset, Stream body)
    {
        var rec = await recordings.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && x.Status == RecordingStatus.Recording);
        if (rec is null) return Result.Failure("ضبط پیدا نشد.");
        if (offset != rec.SizeBytes) return Result.Failure("ترتیب داده‌ها درست نیست.");

        // Read one chunk past the limit so an oversized body is detected without trusting Content-Length.
        using var buffer = new MemoryStream();
        await body.CopyToAsync(new LimitedWrite(buffer, _o.MaxChunkBytes));
        if (buffer.Length > _o.MaxChunkBytes) return Result.Failure("بخش ارسالی بیش از حد بزرگ است.");

        var usage = await GetUsageAsync(userId);
        if (usage.UsedBytes + buffer.Length > usage.QuotaBytes) return Result.Failure("فضای ضبط طرح شما پر شد.");

        await using (var file = new FileStream(Path.Combine(FolderOf(userId), rec.FileName), FileMode.Append, FileAccess.Write))
        {
            buffer.Position = 0;
            await buffer.CopyToAsync(file);
        }
        rec.SizeBytes += buffer.Length;
        recordings.Update(rec);
        await recordings.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> FinishAsync(int userId, int id, int durationSeconds)
    {
        var rec = await recordings.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId);
        if (rec is null) return Result.Failure("ضبط پیدا نشد.");
        rec.Status = RecordingStatus.Ready;
        rec.DurationSeconds = Math.Clamp(durationSeconds, 0, 24 * 3600);
        recordings.Update(rec);
        await recordings.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<List<RecordingListItemViewModel>> ListAsync(int userId) =>
        (await recordings.GetAllAsync(x => x.OwnerUserId == userId))
        .OrderByDescending(x => x.CreatedDate)
        .Select(x => new RecordingListItemViewModel
        {
            Id = x.Id, Title = x.Title, CreatedDate = x.CreatedDate, SizeBytes = x.SizeBytes,
            DurationSeconds = x.DurationSeconds, Ready = x.Status == RecordingStatus.Ready
        }).ToList();

    public async Task<(string Path, string Title)?> GetFileAsync(int userId, int id)
    {
        var rec = await recordings.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId);
        if (rec is null) return null;
        var path = Path.Combine(FolderOf(userId), rec.FileName);
        return File.Exists(path) ? (path, rec.Title) : null;
    }

    public async Task<Result> DeleteAsync(int userId, int id)
    {
        var rec = await recordings.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId);
        if (rec is null) return Result.Failure("ضبط پیدا نشد.");
        var path = Path.Combine(FolderOf(userId), rec.FileName);
        if (File.Exists(path)) File.Delete(path);
        recordings.Delete(rec);
        await recordings.SaveChangesAsync();
        return Result.Success();
    }

    /// <summary>A write-only sink that keeps at most limit+1 bytes, so one oversized request cannot fill memory.</summary>
    private sealed class LimitedWrite(MemoryStream inner, int limit) : Stream
    {
        public override void Write(byte[] b, int o, int c)
        {
            var room = limit + 1 - (int)inner.Length;
            if (room > 0) inner.Write(b, o, Math.Min(c, room));
        }
        public override Task WriteAsync(byte[] b, int o, int c, CancellationToken t) { Write(b, o, c); return Task.CompletedTask; }
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> m, CancellationToken t = default) { Write(m.ToArray(), 0, m.Length); return ValueTask.CompletedTask; }
        public override bool CanRead => false; public override bool CanSeek => false; public override bool CanWrite => true;
        public override long Length => inner.Length; public override long Position { get => inner.Length; set => throw new NotSupportedException(); }
        public override void Flush() { } public override int Read(byte[] b, int o, int c) => throw new NotSupportedException();
        public override long Seek(long o, SeekOrigin s) => throw new NotSupportedException();
        public override void SetLength(long v) => throw new NotSupportedException();
    }
}
