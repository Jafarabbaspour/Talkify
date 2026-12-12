using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Seo;

public sealed class SeoRedirect : BaseEntity
{
    /// <summary>Old path, lower case, no trailing slash, no query string.</summary>
    public string FromPath { get; set; } = string.Empty;

    /// <summary>A site path or an absolute http(s) address.</summary>
    public string ToUrl { get; set; } = string.Empty;

    /// <summary>301 or 302.</summary>
    public int StatusCode { get; set; } = 301;

    public bool IsActive { get; set; } = true;
    public int HitCount { get; set; }
    public DateTime? LastHitDate { get; set; }
}
