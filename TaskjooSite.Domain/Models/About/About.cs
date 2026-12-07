using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.About;

public class About:BaseEntity
{
    public string Title { get; set; }
    public string? Video { get; set; }
    public string? Image { get; set; }
    public string? Text { get; set; }
    public string? TextForFooter { get; set; }
}