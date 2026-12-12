using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Seo;

/// <summary>Site-wide SEO settings. One row (id 1).</summary>
public sealed class SeoSetting : BaseEntity
{
    #region Identity and defaults

    /// <summary>Public origin of the site, e.g. https://chitgarland.ir. Canonicals, sitemap and social tags use it.</summary>
    public string SiteUrl { get; set; } = string.Empty;

    public string SiteName { get; set; } = string.Empty;
    public string DefaultTitle { get; set; } = string.Empty;

    /// <summary>Placeholders: {title} and {site}.</summary>
    public string TitleTemplate { get; set; } = "{title} | {site}";

    public string DefaultDescription { get; set; } = string.Empty;
    public string? DefaultKeywords { get; set; }
    public bool DefaultRobotsIndex { get; set; } = true;
    public bool DefaultRobotsFollow { get; set; } = true;
    public string Language { get; set; } = "fa";

    /// <summary>Open Graph locale, e.g. fa_IR.</summary>
    public string Locale { get; set; } = "fa_IR";

    #endregion

    #region Social

    public string? OgTitle { get; set; }
    public string? OgDescription { get; set; }
    public string OgType { get; set; } = "website";

    /// <summary>Default social sharing image: site path or absolute url.</summary>
    public string? DefaultImage { get; set; }

    public string TwitterCard { get; set; } = "summary_large_image";
    public string? TwitterSite { get; set; }

    #endregion

    #region Structured data

    public bool EnableOrganizationSchema { get; set; } = true;
    public bool EnableBreadcrumbSchema { get; set; } = true;
    public bool EnableContentSchema { get; set; } = true;
    public string? OrganizationName { get; set; }
    public string? OrganizationLogo { get; set; }

    /// <summary>Only rendered when the contact information has a real address.</summary>
    public bool EnableLocalBusinessSchema { get; set; }

    public string LocalBusinessType { get; set; } = "ProfessionalService";
    public string? AddressLocality { get; set; }
    public string? AddressRegion { get; set; }
    public string? PostalCode { get; set; }
    public string AddressCountry { get; set; } = "IR";
    public string? GeoLatitude { get; set; }
    public string? GeoLongitude { get; set; }

    /// <summary>schema.org format, one per line, e.g. Sa-We 09:00-18:00.</summary>
    public string? OpeningHours { get; set; }

    /// <summary>Custom JSON-LD added to every page.</summary>
    public string? CustomStructuredData { get; set; }

    #endregion

    #region Verification

    public string? GoogleVerification { get; set; }
    public string? BingVerification { get; set; }
    public string? YandexVerification { get; set; }

    /// <summary>Other verification tags, one "name=token" per line.</summary>
    public string? OtherVerifications { get; set; }

    #endregion

    #region Dynamic templates

    public string BlogTitleTemplate { get; set; } = "{title}";
    public string BlogDescriptionTemplate { get; set; } = "{summary}";
    public string GuideTitleTemplate { get; set; } = "{title}";
    public string GuideDescriptionTemplate { get; set; } = "{summary}";

    #endregion

    #region Indexing rules

    public bool NoIndexFilteredPages { get; set; } = true;
    public bool NoIndexPaginatedPages { get; set; }

    #endregion

    #region Sitemap and robots

    public bool SitemapEnabled { get; set; } = true;
    public bool SitemapIncludePages { get; set; } = true;
    public bool SitemapIncludeBlogs { get; set; } = true;
    public bool SitemapIncludeGuides { get; set; } = true;
    public bool SitemapIncludeImages { get; set; } = true;

    /// <summary>Paths kept out of the sitemap, one per line; a trailing * matches everything below.</summary>
    public string? SitemapExcludedPaths { get; set; }

    /// <summary>robots.txt body; the Sitemap line is added automatically.</summary>
    public string RobotsTxt { get; set; } = string.Empty;

    #endregion
}
