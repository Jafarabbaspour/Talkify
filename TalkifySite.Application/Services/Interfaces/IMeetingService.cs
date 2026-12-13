using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Interfaces;

public interface IMeetingService
{
    // Host side (user panel)
    Task<MeetingLimits> GetLimitsAsync(int userId);
    Task<List<WebinarPass>> GetUnusedPassesAsync(int userId);
    Task<Result<string>> CreateAsync(int userId, CreateMeetingViewModel model);
    Task<List<MeetingListItemViewModel>> GetUserMeetingsAsync(int userId, MeetingStatus? status);
    Task<MeetingDetailsViewModel?> GetDetailsAsync(int userId, int id);
    Task<CreateMeetingViewModel?> GetForEditAsync(int userId, int id);
    Task<Result> UpdateAsync(int userId, int id, CreateMeetingViewModel model);
    Task SendRemindersAsync();
    Task<Result> CancelAsync(int userId, int id);
    Task<Result> DeleteAsync(int userId, int id);

    // Join side (public link)
    Task<MeetingLobbyViewModel?> GetLobbyAsync(string code, int? userId, string? displayName);
    Task<Result<Guid>> JoinAsync(string code, int? userId, string? name, string? password, Guid? existingKey);
    Task<JoinState?> GetStateAsync(string code, Guid key);
    Task<Result<RoomAccessViewModel>> GetRoomAccessAsync(string code, Guid key);
    Task<MeetingRoomViewModel?> GetRoomAsync(string code, Guid key);
    Task LeaveAsync(string code, Guid key);

    /// <summary>Inserts a prefilled meeting (rooms, webinars) after giving it a code and clamping it to the host's plan.</summary>
    Task<string> CreateSessionAsync(TalkifySite.Domain.Models.Meeting.Meeting m);
    /// <summary>A registered webinar attendee gets in without the lobby: admitted, viewer only.</summary>
    Task<Result<Guid>> JoinAttendeeAsync(string code, int? userId, string name, Guid? existingKey);

    // Host actions inside a meeting
    Task<List<WaitingItemViewModel>> GetWaitingAsync(string code, int userId);
    Task<Result> AdmitAsync(string code, int userId, int participantId, bool allow);
    Task<Result> RemoveParticipantAsync(string code, int userId, int participantId);
    Task<Result<bool>> SetLockedAsync(string code, int userId, bool locked);
    Task<Result> MuteAsync(string code, int userId, int? participantId);
    Task<Result> SetChatAsync(string code, int userId, int? participantId, bool blocked);
    Task<Result> SetSpeakAsync(string code, int userId, int participantId, bool allow);
    Task<Result> EndAsync(string code, int userId);

    /// <summary>Ends meetings past their plan limit or abandoned by everyone. Run by a timer.</summary>
    Task EndExpiredAsync();
}
