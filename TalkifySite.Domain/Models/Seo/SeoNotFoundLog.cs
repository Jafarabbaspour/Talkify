using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Seo;

/// <summary>A public address that answered 404.</summary>
public sealed class SeoNotFoundLog : BaseEntity
{
    public string Path { get; set; } = string.Empty;
    public string? Referrer { get; set; }
    public int HitCount { get; set; } = 1;
    public DateTime LastHitDate { get; set; } = DateTime.Now;
}
