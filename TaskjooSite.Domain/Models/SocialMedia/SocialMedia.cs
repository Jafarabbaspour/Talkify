using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.SocialMedia;

public class SocialMedia:BaseEntity<byte>
{
    #region Properties

    public required string Title { get; set; }

    public required string IconName { get; set; }

    public required string Url { get; set; }

    #endregion
}