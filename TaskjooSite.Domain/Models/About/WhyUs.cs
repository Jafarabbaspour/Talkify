using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.About;

public class WhyUs:BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string? Image { get; set; }
}