using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Faq;

public class Faq:BaseEntity
{
    public string Question { get; set; }
    public string Answer { get; set; }
}