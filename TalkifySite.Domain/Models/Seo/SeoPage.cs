using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Seo;

/// <summary>
/// SEO of one address of the public site. Every empty field falls back to what the page itself provides,
/// then to the site defaults. Built-in rows cover the fixed pages; the admin may add a row for any other address.
/// </summary>
public sealed class SeoPage : BaseEntity
{
    /// <summary>The real route path, lower case, no trailing slash ("/" for the main page).</summary>
    public string Path { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>A fixed page of the site: it cannot be deleted and its path cannot change.</summary>
    public bool IsSystem { get; set; }

    /// <summary>New public address of the page; the real path then redirects (301) to it.</summary>
    public string? CustomSlug { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Keywords { get; set; }
    public string? CanonicalUrl { get; set; }

    /// <summary>null: decided by the page type and the site default.</summary>
    public bool? RobotsIndex { get; set; }

    public bool? RobotsFollow { get; set; }
    public string? OgTitle { get; set; }
    public string? OgDescription { get; set; }
    public string? OgType { get; set; }
    public string? Image { get; set; }
    public string? ImageAlt { get; set; }
    public string? TwitterCard { get; set; }
    public string? StructuredData { get; set; }
    public bool IncludeInSitemap { get; set; } = true;
}
