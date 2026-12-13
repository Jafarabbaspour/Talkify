using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Meeting;

namespace TalkifySite.Domain.ViewModels.Meeting;

public record MeetingLimits(int Capacity, int MaxMinutes, string PlanName, int StorageMb, int MaxCameras = 0);

/// <summary>A bought webinar pass that no webinar has used yet.</summary>
public record WebinarPass(int UserPlanId, string Title, int Capacity, int MaxCameras);

public class CreateMeetingViewModel
{
    [Required(ErrorMessage = "عنوان جلسه را بنویسید.")]
    [MaxLength(200)]
    public string Title { get; set; } = "";
    [MaxLength(2000)]
    public string? Description { get; set; }
    public MeetingType Type { get; set; } = MeetingType.Scheduled;
    public DateTime? Date { get; set; }
    public TimeSpan? Time { get; set; }
    [Range(15, 480)]
    public int DurationMinutes { get; set; } = 45;
    [Range(2, 500)]
    public int MaxParticipants { get; set; } = 20;
    [MinLength(4, ErrorMessage = "رمز دست‌کم ۴ نویسه باشد.")]
    public string? Password { get; set; }
    public bool WaitingRoom { get; set; } = true;
    public bool AutoRecord { get; set; }
    public bool AllowMic { get; set; } = true;
    public bool AllowCamera { get; set; } = true;
    public bool AllowShare { get; set; }
    public bool AllowChat { get; set; } = true;
}

public class MeetingListItemViewModel
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public MeetingType Type { get; set; }
    public MeetingStatus Status { get; set; }
    public DateTime StartAt { get; set; }
    public int DurationMinutes { get; set; }
    public int ParticipantCount { get; set; }
}

public class MeetingParticipantItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsHost { get; set; }
    public DateTime? JoinedAt { get; set; }
    public DateTime? LeftAt { get; set; }
}

public class MeetingDetailsViewModel : MeetingListItemViewModel
{
    public string? Description { get; set; }
    public bool HasPassword { get; set; }
    public bool WaitingRoom { get; set; }
    public bool AutoRecord { get; set; }
    public int MaxParticipants { get; set; }
    public bool AllowMic { get; set; }
    public bool AllowCamera { get; set; }
    public bool AllowShare { get; set; }
    public bool AllowChat { get; set; }
    public List<MeetingParticipantItemViewModel> Participants { get; set; } = [];
}

public class MeetingLobbyViewModel
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string HostName { get; set; } = "";
    public MeetingStatus Status { get; set; }
    public bool HasPassword { get; set; }
    public bool IsWebinar { get; set; }
    public bool IsHost { get; set; }
    public string DefaultName { get; set; } = "";
}

public class RoomAccessViewModel
{
    public string Url { get; set; } = "";
    public string Token { get; set; } = "";
    public bool IsHost { get; set; }
    public string Name { get; set; } = "";
    public DateTime? ExpiresAt { get; set; }
}

public class MeetingRoomViewModel
{
    public int MaxCameras { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public bool IsHost { get; set; }
    public bool AutoRecord { get; set; }
    public bool AllowChat { get; set; }
    public bool IsLocked { get; set; }
    public bool IsWebinar { get; set; }
    public bool ChatClosed { get; set; }
    /// <summary>A webinar attendee: watches and chats; speaks only when the host allows it.</summary>
    public bool IsViewer { get; set; }
}

public class WaitingItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public record JoinState(string State, bool Live);

public class RecordingListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime CreatedDate { get; set; }
    public long SizeBytes { get; set; }
    public int DurationSeconds { get; set; }
    public bool Ready { get; set; }
}

public record RecordingUsage(long UsedBytes, int QuotaMb, string PlanName)
{
    public long QuotaBytes => QuotaMb * 1024L * 1024L;
    public int Percent => QuotaBytes == 0 ? 0 : (int)Math.Min(100, UsedBytes * 100 / QuotaBytes);
}

public class RoomFormViewModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "نام اتاق را بنویسید.")] [MaxLength(100)]
    public string Name { get; set; } = "";
    [MaxLength(500)]
    public string? Description { get; set; }
    [Range(2, 500, ErrorMessage = "ظرفیت عددی بین ۲ تا ۵۰۰ باشد.")]
    public int Capacity { get; set; } = 20;
    public RoomAccess Access { get; set; } = RoomAccess.Approval;
    [MinLength(4, ErrorMessage = "رمز دست‌کم ۴ نویسه باشد.")]
    public string? Password { get; set; }
}

public class RoomListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Slug { get; set; } = "";
    public int Capacity { get; set; }
    public RoomAccess Access { get; set; }
    public bool HasPassword { get; set; }
    public bool IsOpen { get; set; }
    public DateTime? LastActivity { get; set; }
}

public record RoomOpenResult(string? Code, bool NeedsLogin, string? Error);

public class WebinarFormViewModel
{
    [Required(ErrorMessage = "عنوان وبینار را بنویسید.")] [MaxLength(200)]
    public string Title { get; set; } = "";
    [MaxLength(2000)]
    public string? Description { get; set; }
    [Required(ErrorMessage = "تاریخ را انتخاب کنید.")]
    public DateTime? Date { get; set; }
    [Required(ErrorMessage = "ساعت را وارد کنید.")]
    public TimeSpan? Time { get; set; }
    [Range(15, 480)]
    public int DurationMinutes { get; set; } = 60;
    [Range(2, 100000, ErrorMessage = "ظرفیت دست‌کم ۲ نفر است.")]
    public int Capacity { get; set; } = 100;
    [Required(ErrorMessage = "نام سخنران را بنویسید.")] [MaxLength(100)]
    public string Speaker { get; set; } = "";
    /// <summary>The webinar pass to spend on this webinar. Null = the subscription.</summary>
    public int? PassId { get; set; }
    [MaxLength(500)]
    public string? Topics { get; set; }
    public bool AllowChat { get; set; } = true;
    public bool AutoRecord { get; set; }
}

public class WebinarListItemViewModel
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public DateTime StartAt { get; set; }
    public MeetingStatus Status { get; set; }
    public int Capacity { get; set; }
    public int Registered { get; set; }
    public int Attended { get; set; }
}

public class WebinarDetailsViewModel : WebinarListItemViewModel
{
    public string Speaker { get; set; } = "";
    public string? Topics { get; set; }
    public string? Description { get; set; }
    public List<WebinarRegistrantViewModel> Registrants { get; set; } = [];
}

public record WebinarRegistrantViewModel(string Name, string Mobile, string? Email, DateTime RegisteredAt, bool Attended);

public class WebinarPublicViewModel
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string Speaker { get; set; } = "";
    public string? Topics { get; set; }
    public DateTime StartAt { get; set; }
    public MeetingStatus Status { get; set; }
    public int Remaining { get; set; }
    public bool IsRegistered { get; set; }
    public string? RegisteredName { get; set; }
}

public class WebinarRegisterViewModel
{
    [Required(ErrorMessage = "نام خود را بنویسید.")] [MaxLength(100)]
    public string Name { get; set; } = "";
    [Required(ErrorMessage = "شماره موبایل را بنویسید.")] [RegularExpression(@"^09[0-9]{9}$", ErrorMessage = "شماره موبایل درست نیست.")]
    public string Mobile { get; set; } = "";
    [EmailAddress(ErrorMessage = "ایمیل درست نیست.")] [MaxLength(200)]
    public string? Email { get; set; }
}
