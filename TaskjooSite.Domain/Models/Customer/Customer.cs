using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Customer;

public class Customer:BaseEntity
{
    public string Title { get; set; }
    public string Image { get; set; }
    public string? Url { get; set; }
}