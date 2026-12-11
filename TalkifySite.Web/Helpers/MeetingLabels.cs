using TalkifySite.Domain.Enums.Meeting;

namespace TalkifySite.Web.Helpers;

/// <summary>Persian labels of the meeting enums for the views.</summary>
public static class MeetingLabels
{
    public static (string Text, string Kind) StatusOf(MeetingStatus s) => s switch
    {
        MeetingStatus.Live => ("در حال برگزاری", "success"),
        MeetingStatus.Ended => ("برگزارشده", "success"),
        MeetingStatus.Canceled => ("لغوشده", "danger"),
        _ => ("پیش رو", "")
    };

    public static string TypeOf(MeetingType t) => t switch
    {
        MeetingType.Instant => "فوری",
        MeetingType.Room => "اتاق همیشگی",
        MeetingType.Webinar => "وبینار",
        _ => "گروهی"
    };
}
