using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.About;

public class AboutSummary:BaseEntity
{
    public string Title { get; set; }
    public string Image { get; set; }
}