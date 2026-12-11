using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.License;

public class License:BaseEntity
{
    public string Title { get; set; }
    public string Image { get; set; }
    public string? Url { get; set; }
}