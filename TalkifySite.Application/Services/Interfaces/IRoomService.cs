using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Interfaces;

public interface IRoomService
{
    Task<List<RoomListItemViewModel>> ListAsync(int userId);
    Task<RoomFormViewModel?> GetAsync(int userId, int id);
    /// <summary>Creates (Id = 0) or updates a room the user owns.</summary>
    Task<Result> SaveAsync(int userId, RoomFormViewModel model);
    Task<Result> DeleteAsync(int userId, int id);

    /// <summary>Public link /r/{slug}: finds the room's open session or starts a new one, after the room's access rule.</summary>
    Task<RoomOpenResult> OpenAsync(string slug, int? userId);
}
