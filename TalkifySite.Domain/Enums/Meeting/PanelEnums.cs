using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Meeting;

public enum ContactGroup
{
    [Display(Name = "تیم")] Team,
    [Display(Name = "مشتری")] Customer,
    [Display(Name = "همکار")] Colleague
}

public enum NotificationType
{
    [Display(Name = "دعوت")] Invite,
    [Display(Name = "یادآوری")] Reminder,
    [Display(Name = "تغییرات")] Change,
    [Display(Name = "افراد")] People,
    [Display(Name = "سامانه")] System
}
