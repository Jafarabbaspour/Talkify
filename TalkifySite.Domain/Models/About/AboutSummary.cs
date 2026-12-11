using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.About;

public class AboutSummary:BaseEntity
{
    public string Title { get; set; }
    public string Image { get; set; }
}