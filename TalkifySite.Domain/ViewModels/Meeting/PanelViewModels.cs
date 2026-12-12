using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Enums.Wallet;

namespace TalkifySite.Domain.ViewModels.Meeting;

#region Contacts, notifications, messages

public class ContactFormViewModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "نام را بنویسید.")] [MaxLength(100)]
    public string Name { get; set; } = "";
    [EmailAddress(ErrorMessage = "ایمیل درست نیست.")] [MaxLength(200)]
    public string? Email { get; set; }
    [RegularExpression(@"^09[0-9]{9}$", ErrorMessage = "شماره موبایل درست نیست.")]
    public string? Mobile { get; set; }
    public ContactGroup Group { get; set; }
}

public class ContactListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Email { get; set; }
    public string? Mobile { get; set; }
    public ContactGroup Group { get; set; }
    public DateTime? LastInteractionAt { get; set; }
    /// <summary>The contact is a registered user, so messages and in-app invitations work.</summary>
    public bool IsMember { get; set; }
}

public class NotificationItemViewModel
{
    public int Id { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = "";
    public string? Body { get; set; }
    public string? Link { get; set; }
    public bool IsRead { get; set; }
    public DateTime Date { get; set; }
}

public class ConversationItemViewModel
{
    public int OtherUserId { get; set; }
    public string Name { get; set; } = "";
    public string LastText { get; set; } = "";
    public DateTime LastAt { get; set; }
    public int Unread { get; set; }
}

public class ChatMessageViewModel
{
    public int Id { get; set; }
    public bool Mine { get; set; }
    public string Text { get; set; } = "";
    public DateTime At { get; set; }
}

public class ChatThreadViewModel
{
    public int OtherUserId { get; set; }
    public string OtherName { get; set; } = "";
    public List<ChatMessageViewModel> Messages { get; set; } = [];
}

#endregion

#region Dashboard

public class DashboardViewModel
{
    public string Greeting { get; set; } = "";
    public int TotalMeetings { get; set; }
    public int EndedThisMonth { get; set; }
    public int EndedLastMonth { get; set; }
    public int UpcomingCount { get; set; }
    public DateTime? NextAt { get; set; }
    public int TalkMinutesThisMonth { get; set; }
    public int ParticipantsThisMonth { get; set; }
    public long StorageUsedBytes { get; set; }
    public int StorageQuotaMb { get; set; }
    public List<MeetingListItemViewModel> Upcoming { get; set; } = [];
    public List<MeetingListItemViewModel> Recent { get; set; } = [];
    /// <summary>Meetings per day for the current week, Saturday first.</summary>
    public int[] WeekCounts { get; set; } = new int[7];
    public List<NotificationItemViewModel> Activity { get; set; } = [];
    public List<RoomListItemViewModel> Rooms { get; set; } = [];
}

#endregion
