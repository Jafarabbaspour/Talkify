using TalkifySite.Data.Statics;
using TalkifySite.Domain.Models.Seo;

namespace TalkifySite.Data.Seeds;

/// <summary>
/// Starting SEO values. They are the titles, descriptions and social tags the views had in code before
/// the SEO module, so nothing is lost. The admin edits them from then on.
/// </summary>
public static class SeoSeeds
{
    private const string HomeDescription =
        "تاکیفای؛ جلسه آنلاین، وبینار و گفتگوی تیمی به فارسی، با ضبط جلسه، اتاق انتظار و کنترل دسترسی.";

    private const string HomeTitle = "تاکیفای | جلسه آنلاین و همکاری تیمی";

    public static SeoSetting Setting { get; } = new()
    {
        Id = 1,
        CreatedDate = SeedStaticDateTime.Date,
        // the admin sets the real domain before launch
        SiteUrl = "https://localhost",
        SiteName = "تاکیفای",
        DefaultTitle = HomeTitle,
        TitleTemplate = "{title} | {site}",
        DefaultDescription = HomeDescription,
        OrganizationName = "Talkify",
        // fixed text, not interpolated: HasData compares it between migrations
        RobotsTxt = "User-agent: *\n" +
                    "Allow: /\n" +
                    "Disallow: /admin\n" +
                    "Disallow: /Admin\n" +
                    "Disallow: /userpanel\n" +
                    "Disallow: /Userpanel\n" +
                    "Disallow: /payment/\n" +
                    "Disallow: /start-pay/\n" +
                    "Disallow: /support-chat/\n" +
                    "Disallow: /captcha/\n" +
                    "Disallow: /m/\n" +
                    "Disallow: /r/"
    };

    public static List<SeoPage> Pages { get; } =
    [
        Page(1, "/", "صفحه اصلی", HomeTitle, HomeDescription),
        Page(2, "/features", "امکانات", "امکانات تاکیفای",
            "همه امکانات تاکیفای: جلسه تصویری، اشتراک صفحه، ضبط، اتاق انتظار، وبینار و گفتگوی تیمی."),
        Page(3, "/use-cases", "کاربردها", "کاربردهای تاکیفای",
            "تاکیفای برای تیم‌ها، کلاس‌های آنلاین، مشاوره و برگزاری وبینار چه می‌کند."),
        Page(4, "/pricing", "تعرفه‌ها", "تعرفه‌ها و طرح‌ها",
            "طرح‌های تاکیفای را از نظر ظرفیت جلسه، مدت و فضای ضبط مقایسه کنید و متناسب با تیم خود انتخاب کنید."),
        Page(5, "/about", "درباره ما", "درباره ما", "با تاکیفای و هدف آن از ساخت ابزار ارتباط آنلاین آشنا شوید."),
        Page(6, "/contact", "تماس با ما", "تماس با ما",
            "برای پرسش، پیشنهاد یا گزارش مشکل با تیم تاکیفای در ارتباط باشید."),
        Page(7, "/faq", "پرسش‌های پرتکرار", "پرسش‌های پرتکرار",
            "پاسخ پرسش‌های رایج درباره برگزاری جلسه، حساب کاربری، طرح‌ها و پرداخت در تاکیفای."),
        Page(8, "/blog", "وبلاگ", "وبلاگ تاکیفای",
            "نوشته‌هایی درباره جلسه آنلاین، کار تیمی از راه دور و استفاده بهتر از تاکیفای."),
        Page(9, "/help-desk", "مرکز راهنما", "مرکز راهنما",
            "راهنماهای کوتاه و کاربردی برای کار با تاکیفای، همراه با ویدیو."),
        Page(10, "/rules", "قوانین استفاده", "قوانین استفاده", "شرایط استفاده از خدمات تاکیفای."),
        Page(11, "/privacy", "حریم خصوصی", "حریم خصوصی", "تاکیفای با اطلاعات کاربران چه می‌کند.")
    ];

    private static SeoPage Page(int id, string path, string name, string title, string description,
        bool index = true) => new()
    {
        Id = id,
        CreatedDate = SeedStaticDateTime.Date,
        Path = path,
        Name = name,
        IsSystem = true,
        Title = title,
        Description = description,
        RobotsIndex = index ? null : false,
        RobotsFollow = index ? null : false,
        IncludeInSitemap = index
    };
}
