using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.TargetAudience;

public class TargetAudience:BaseEntity
{
    public string Title { get; set; }
    public string Image { get; set; }
    public string ShortDescription { get; set; }
    public string? Description { get; set; }
}