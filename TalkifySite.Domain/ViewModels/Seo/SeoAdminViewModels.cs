using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.Seo;

// Each section of the admin form posts its own view model, so saving one section never clears another.
// Property names match SeoSetting.

public class SeoGlobalViewModel
{
    private const string Required = "{0} را وارد کنید";
    private const string TooLong = "{0} حداکثر {1} نویسه است";

    [Display(Name = "نشانی اصلی سایت"), Required(ErrorMessage = Required), StringLength(200, ErrorMessage = TooLong)]
    public string SiteUrl { get; set; } = "";

    [Display(Name = "نام سایت"), Required(ErrorMessage = Required), StringLength(100, ErrorMessage = TooLong)]
    public string SiteName { get; set; } = "";

    [Display(Name = "عنوان پیش‌فرض"), Required(ErrorMessage = Required), StringLength(200, ErrorMessage = TooLong)]
    public string DefaultTitle { get; set; } = "";

    [Display(Name = "قالب عنوان"), Required(ErrorMessage = Required), StringLength(200, ErrorMessage = TooLong)]
    public string TitleTemplate { get; set; } = "";

    [Display(Name = "توضیحات پیش‌فرض"), Required(ErrorMessage = Required), StringLength(500, ErrorMessage = TooLong)]
    public string DefaultDescription { get; set; } = "";

    [Display(Name = "کلمات کلیدی پیش‌فرض"), StringLength(500, ErrorMessage = TooLong)]
    public string? DefaultKeywords { get; set; }

    [Display(Name = "اجازه‌ی ایندکس (index)")]
    public bool DefaultRobotsIndex { get; set; }

    [Display(Name = "دنبال کردن پیوندها (follow)")]
    public bool DefaultRobotsFollow { get; set; }

    [Display(Name = "زبان (lang)"), Required(ErrorMessage = Required),
     RegularExpression("^[a-zA-Z]{2,3}(-[a-zA-Z0-9]{2,8})?$", ErrorMessage = "{0} معتبر نیست")]
    public string Language { get; set; } = "";

    [Display(Name = "locale"), Required(ErrorMessage = Required),
     RegularExpression("^[a-z]{2,3}_[A-Z]{2}$", ErrorMessage = "{0} باید مانند fa_IR باشد")]
    public string Locale { get; set; } = "";

    [Display(Name = "عنوان Open Graph صفحه اصلی"), StringLength(200, ErrorMessage = TooLong)]
    public string? OgTitle { get; set; }

    [Display(Name = "توضیحات Open Graph صفحه اصلی"), StringLength(500, ErrorMessage = TooLong)]
    public string? OgDescription { get; set; }

    [Display(Name = "نوع Open Graph"), Required(ErrorMessage = Required), RegularExpression("^[a-z._]{1,50}$", ErrorMessage = "{0} معتبر نیست")]
    public string OgType { get; set; } = "";

    [Display(Name = "تصویر پیش‌فرض اشتراک‌گذاری"), StringLength(600, ErrorMessage = TooLong)]
    public string? DefaultImage { get; set; }

    [Display(Name = "بارگذاری تصویر جدید")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "نوع کارت X / Twitter"), RegularExpression("^(summary|summary_large_image)$", ErrorMessage = "{0} معتبر نیست")]
    public string TwitterCard { get; set; } = "summary_large_image";

    [Display(Name = "نام کاربری X / Twitter"), RegularExpression("^@[A-Za-z0-9_]{1,30}$", ErrorMessage = "{0} باید با @ شروع شود")]
    public string? TwitterSite { get; set; }
}

public class SeoTemplatesViewModel
{
    private const string Required = "{0} را وارد کنید";

    [Display(Name = "قالب عنوان مقاله"), Required(ErrorMessage = Required), StringLength(300)]
    public string BlogTitleTemplate { get; set; } = "";

    [Display(Name = "قالب توضیحات مقاله"), Required(ErrorMessage = Required), StringLength(500)]
    public string BlogDescriptionTemplate { get; set; } = "";

    [Display(Name = "قالب عنوان راهنما"), Required(ErrorMessage = Required), StringLength(300)]
    public string GuideTitleTemplate { get; set; } = "";

    [Display(Name = "قالب توضیحات راهنما"), Required(ErrorMessage = Required), StringLength(500)]
    public string GuideDescriptionTemplate { get; set; } = "";
}

public class SeoTechnicalViewModel
{
    [Display(Name = "کد تأیید Google Search Console"), StringLength(200)]
    public string? GoogleVerification { get; set; }

    [Display(Name = "کد تأیید Bing Webmaster"), StringLength(200)]
    public string? BingVerification { get; set; }

    [Display(Name = "کد تأیید Yandex"), StringLength(200)]
    public string? YandexVerification { get; set; }

    [Display(Name = "سایر کدهای تأیید (هر خط name=token)"), StringLength(2000)]
    public string? OtherVerifications { get; set; }

    [Display(Name = "داده‌ی ساختاریافته‌ی سازمان و وب‌سایت")]
    public bool EnableOrganizationSchema { get; set; }

    [Display(Name = "داده‌ی ساختاریافته‌ی مسیر صفحه (Breadcrumb)")]
    public bool EnableBreadcrumbSchema { get; set; }

    [Display(Name = "داده‌ی ساختاریافته‌ی آگهی، مقاله و خبر")]
    public bool EnableContentSchema { get; set; }

    [Display(Name = "نام سازمان"), StringLength(200)]
    public string? OrganizationName { get; set; }

    [Display(Name = "نشانی لوگوی سازمان"), StringLength(600)]
    public string? OrganizationLogo { get; set; }

    [Display(Name = "کسب‌وکار محلی (LocalBusiness)")]
    public bool EnableLocalBusinessSchema { get; set; }

    [Display(Name = "نوع کسب‌وکار"), RegularExpression("^(LocalBusiness|RealEstateAgent)$", ErrorMessage = "{0} معتبر نیست")]
    public string LocalBusinessType { get; set; } = "RealEstateAgent";

    [Display(Name = "شهر"), StringLength(100)]
    public string? AddressLocality { get; set; }

    [Display(Name = "استان"), StringLength(100)]
    public string? AddressRegion { get; set; }

    [Display(Name = "کد پستی"), StringLength(20)]
    public string? PostalCode { get; set; }

    [Display(Name = "کد کشور"), Required(ErrorMessage = "{0} را وارد کنید"), RegularExpression("^[A-Z]{2}$", ErrorMessage = "{0} دو حرف بزرگ است")]
    public string AddressCountry { get; set; } = "IR";

    [Display(Name = "عرض جغرافیایی"), RegularExpression(@"^-?\d{1,2}(\.\d+)?$", ErrorMessage = "{0} معتبر نیست")]
    public string? GeoLatitude { get; set; }

    [Display(Name = "طول جغرافیایی"), RegularExpression(@"^-?\d{1,3}(\.\d+)?$", ErrorMessage = "{0} معتبر نیست")]
    public string? GeoLongitude { get; set; }

    [Display(Name = "ساعت کاری (هر خط مانند Sa-We 09:00-18:00)"), StringLength(1000)]
    public string? OpeningHours { get; set; }

    [Display(Name = "داده‌ی ساختاریافته‌ی سفارشی همه‌ی صفحه‌ها (JSON-LD)"), StringLength(8000)]
    public string? CustomStructuredData { get; set; }

    [Display(Name = "noindex برای صفحه‌های فیلتر و جست‌وجوی داخلی")]
    public bool NoIndexFilteredPages { get; set; }

    [Display(Name = "noindex برای صفحه‌ی دوم به بعد فهرست‌ها")]
    public bool NoIndexPaginatedPages { get; set; }

}

public class SeoSitemapViewModel
{
    [Display(Name = "نقشه‌ی سایت فعال باشد")]
    public bool SitemapEnabled { get; set; }

    [Display(Name = "صفحه‌های ثابت")]
    public bool SitemapIncludePages { get; set; }

    [Display(Name = "مقالات")]
    public bool SitemapIncludeBlogs { get; set; }

    [Display(Name = "راهنماها")]
    public bool SitemapIncludeGuides { get; set; }

    [Display(Name = "تصویرها")]
    public bool SitemapIncludeImages { get; set; }

    [Display(Name = "نشانی‌های حذف‌شده از نقشه (هر خط یک مسیر؛ * در پایان یعنی همه‌ی زیرشاخه‌ها)"), StringLength(4000)]
    public string? SitemapExcludedPaths { get; set; }

    [Display(Name = "متن robots.txt"), Required(ErrorMessage = "{0} را وارد کنید"), StringLength(8000)]
    public string RobotsTxt { get; set; } = "";
}

public class SeoPageEditViewModel
{
    private const string TooLong = "{0} حداکثر {1} نویسه است";

    public int Id { get; set; }
    public bool IsSystem { get; set; }

    [Display(Name = "نام صفحه"), Required(ErrorMessage = "{0} را وارد کنید"), StringLength(200, ErrorMessage = TooLong)]
    public string Name { get; set; } = "";

    [Display(Name = "مسیر صفحه"), Required(ErrorMessage = "{0} را وارد کنید"), StringLength(450, ErrorMessage = TooLong)]
    public string Path { get; set; } = "";

    [Display(Name = "نشانی جدید (slug)"), StringLength(200, ErrorMessage = TooLong)]
    public string? CustomSlug { get; set; }

    [Display(Name = "عنوان سئو"), StringLength(200, ErrorMessage = TooLong)]
    public string? Title { get; set; }

    [Display(Name = "توضیحات متا"), StringLength(500, ErrorMessage = TooLong)]
    public string? Description { get; set; }

    [Display(Name = "کلمات کلیدی"), StringLength(500, ErrorMessage = TooLong)]
    public string? Keywords { get; set; }

    [Display(Name = "نشانی canonical"), StringLength(600, ErrorMessage = TooLong)]
    public string? CanonicalUrl { get; set; }

    [Display(Name = "ایندکس")]
    public bool? RobotsIndex { get; set; }

    [Display(Name = "دنبال کردن پیوندها")]
    public bool? RobotsFollow { get; set; }

    [Display(Name = "عنوان Open Graph"), StringLength(200, ErrorMessage = TooLong)]
    public string? OgTitle { get; set; }

    [Display(Name = "توضیحات Open Graph"), StringLength(500, ErrorMessage = TooLong)]
    public string? OgDescription { get; set; }

    [Display(Name = "نوع Open Graph"), RegularExpression("^[a-z._]{1,50}$", ErrorMessage = "{0} معتبر نیست")]
    public string? OgType { get; set; }

    [Display(Name = "تصویر اشتراک‌گذاری"), StringLength(600, ErrorMessage = TooLong)]
    public string? Image { get; set; }

    [Display(Name = "متن جایگزین تصویر (alt)"), StringLength(200, ErrorMessage = TooLong)]
    public string? ImageAlt { get; set; }

    [Display(Name = "بارگذاری تصویر جدید")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "نوع کارت X / Twitter"), RegularExpression("^(summary|summary_large_image)$", ErrorMessage = "{0} معتبر نیست")]
    public string? TwitterCard { get; set; }

    [Display(Name = "داده‌ی ساختاریافته‌ی این صفحه (JSON-LD)"), StringLength(8000, ErrorMessage = TooLong)]
    public string? StructuredData { get; set; }

    [Display(Name = "در نقشه‌ی سایت باشد")]
    public bool IncludeInSitemap { get; set; } = true;

    /// <summary>What the page shows today when the fields above are empty; for the previews.</summary>
    public SeoHeadViewModel? Preview { get; set; }

    public string SiteUrl { get; set; } = "";
}

public class SeoPageListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public string? CustomSlug { get; set; }
    public bool IsSystem { get; set; }
    public bool Indexable { get; set; }
    public bool InSitemap { get; set; }
    public List<string> Issues { get; set; } = [];
}

public class SeoPageListViewModel
{
    public string? Search { get; set; }

    /// <summary>all, indexed, noindex, issues, custom</summary>
    public string Filter { get; set; } = "all";

    public List<SeoPageListItemViewModel> Items { get; set; } = [];
}

public class SeoRedirectViewModel
{
    public int Id { get; set; }

    [Display(Name = "نشانی قدیمی"), Required(ErrorMessage = "{0} را وارد کنید"), StringLength(450)]
    public string FromPath { get; set; } = "";

    [Display(Name = "نشانی جدید"), Required(ErrorMessage = "{0} را وارد کنید"), StringLength(1000)]
    public string ToUrl { get; set; } = "";

    [Display(Name = "نوع")]
    public int StatusCode { get; set; } = 301;

    [Display(Name = "فعال")]
    public bool IsActive { get; set; } = true;
}

public class SeoRedirectRowViewModel : SeoRedirectViewModel
{
    public int HitCount { get; set; }
    public DateTime? LastHitDate { get; set; }
}

public class SeoNotFoundRowViewModel
{
    public int Id { get; set; }
    public string Path { get; set; } = "";
    public string? Referrer { get; set; }
    public int HitCount { get; set; }
    public DateTime LastHitDate { get; set; }
}

public class SeoRedirectsPageViewModel
{
    public string? Search { get; set; }
    public SeoRedirectViewModel Form { get; set; } = new();
    public List<SeoRedirectRowViewModel> Redirects { get; set; } = [];
    public List<SeoNotFoundRowViewModel> NotFound { get; set; } = [];
}

public enum SeoIssueLevel
{
    Error = 1,
    Warning = 2,
    Notice = 3
}

public record SeoIssue(SeoIssueLevel Level, string Message);

public class SeoAuditPageViewModel
{
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public string Kind { get; set; } = "";

    /// <summary>The admin row of this address, when there is one.</summary>
    public int? PageId { get; set; }

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Indexable { get; set; }
    public List<SeoIssue> Issues { get; set; } = [];
}

public class SeoAuditViewModel
{
    public string? Search { get; set; }

    /// <summary>all, error, warning</summary>
    public string Filter { get; set; } = "all";

    public int CheckedCount { get; set; }
    public int IndexableCount { get; set; }
    public int ErrorCount { get; set; }
    public int WarningCount { get; set; }

    /// <summary>Share of indexable pages with no error and no warning.</summary>
    public int Score { get; set; }

    public List<SeoIssue> SiteIssues { get; set; } = [];
    public List<SeoAuditPageViewModel> Pages { get; set; } = [];
}
