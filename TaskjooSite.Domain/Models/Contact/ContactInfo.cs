using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Contact;

public class ContactInfo:BaseEntity
{
    public string TimeToContact { get; set; }
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}