using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Faq;

public class Faq:BaseEntity
{
    public string Question { get; set; }
    public string Answer { get; set; }
}