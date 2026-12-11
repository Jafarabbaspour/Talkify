using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Contact;

public class ContactInfo:BaseEntity
{
    public string TimeToContact { get; set; }
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}