using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.User;

/// <summary>Who may share their screen in a new meeting.</summary>
public enum ScreenSharePolicy : byte
{
    [Display(Name = "فقط میزبان")]
    HostOnly,

    [Display(Name = "همه شرکت‌کنندگان")]
    Everyone,
}

/// <summary>How a new meeting is recorded.</summary>
public enum RecordingMode : byte
{
    [Display(Name = "دستی")]
    Manual,

    [Display(Name = "خودکار")]
    Automatic,

    [Display(Name = "غیرفعال")]
    Disabled,
}
