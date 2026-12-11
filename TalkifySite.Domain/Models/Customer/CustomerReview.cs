using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Customer;

public class CustomerReview:BaseEntity
{
    public string Name { get; set; }
    public string Review { get; set; }
    public string? TitleOfCustomer { get; set; }
    public string? Image { get; set; }
    public bool ShowInMainPage { get; set; }
}