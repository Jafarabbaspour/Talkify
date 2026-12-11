using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Meeting;

public enum MeetingType
{
    [Display(Name = "فوری")] Instant,
    [Display(Name = "زمان‌بندی‌شده")] Scheduled,
    [Display(Name = "اتاق همیشگی")] Room,
    [Display(Name = "وبینار")] Webinar
}

public enum MeetingStatus
{
    [Display(Name = "پیش رو")] Scheduled,
    [Display(Name = "در حال برگزاری")] Live,
    [Display(Name = "برگزارشده")] Ended,
    [Display(Name = "لغوشده")] Canceled
}

public enum ParticipantStatus
{
    Waiting,
    Admitted,
    Denied,
    Left
}

public enum RecordingStatus
{
    Recording,
    Ready
}

public enum RoomAccess
{
    [Display(Name = "هر کس با لینک")] Anyone,
    [Display(Name = "با تأیید میزبان")] Approval,
    [Display(Name = "با رمز")] Password,
    [Display(Name = "فقط کاربران واردشده")] SignedIn
}
