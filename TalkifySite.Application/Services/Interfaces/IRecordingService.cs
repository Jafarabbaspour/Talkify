using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Interfaces;

public interface IRecordingService
{
    /// <summary>Opens a recording for a live meeting the user hosts. Fails when the plan has no storage left.</summary>
    Task<Result<int>> StartAsync(string code, int userId);

    /// <summary>Appends one chunk. offset must equal the bytes stored so far, so a lost or repeated chunk can never corrupt the file.</summary>
    Task<Result> AppendAsync(int userId, int id, long offset, Stream body);

    Task<Result> FinishAsync(int userId, int id, int durationSeconds);
    Task<List<RecordingListItemViewModel>> ListAsync(int userId);
    Task<RecordingUsage> GetUsageAsync(int userId);

    /// <summary>Full path of the user's own finished recording, or null.</summary>
    Task<(string Path, string Title)?> GetFileAsync(int userId, int id);

    Task<Result> DeleteAsync(int userId, int id);
}
