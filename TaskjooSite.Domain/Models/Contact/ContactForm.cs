using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Contact;

public class ContactForm:BaseEntity
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string Subject { get; set; }
    public string Text { get; set; }
    public string? Answer { get; set; }
}