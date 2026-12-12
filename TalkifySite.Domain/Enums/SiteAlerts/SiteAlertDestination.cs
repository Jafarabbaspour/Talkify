using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.SiteAlerts;

/// <summary>
/// Places of the site where an alert can be shown. Values are stored: never renumber, only append.
/// Site pages start at 1, user panel pages at 101.
/// </summary>
public enum SiteAlertDestination : short
{
    [Display(Name = "صفحه اصلی - زیر بخش معرفی")] HomeUnderHero = 1,
    [Display(Name = "صفحه اصلی - بالای فوتر")] HomeAboveFooter = 2,
    [Display(Name = "تعرفه‌ها - بالای طرح‌ها")] Pricing = 3,
    [Display(Name = "امکانات - بالای صفحه")] Features = 4,
    [Display(Name = "وبلاگ - بالای لیست")] BlogList = 5,
    [Display(Name = "وبلاگ - بالای مقاله")] BlogDetail = 6,
    [Display(Name = "راهنما - بالای لیست")] HelpList = 7,
    [Display(Name = "تماس با ما - بالای فرم")] Contact = 8,

    [Display(Name = "پنل کاربری - داشبورد")] UserpanelDashboard = 101,
    [Display(Name = "پنل کاربری - جلسه‌ها")] UserpanelMeetings = 102,
    [Display(Name = "پنل کاربری - ساخت جلسه")] UserpanelNewMeeting = 103,
    [Display(Name = "پنل کاربری - ضبط‌ها")] UserpanelRecordings = 104,
    [Display(Name = "پنل کاربری - اشتراک و خرید طرح")] UserpanelSubscription = 105,
    [Display(Name = "پنل کاربری - کیف پول")] UserpanelWallet = 106,
    [Display(Name = "پنل کاربری - تیکت‌ها")] UserpanelTickets = 107,
    [Display(Name = "پنل کاربری - پروفایل")] UserpanelProfile = 108,
    [Display(Name = "پنل کاربری - وبینارها")] UserpanelWebinars = 109,
    [Display(Name = "پنل کاربری - اتاق‌ها")] UserpanelRooms = 110
}
