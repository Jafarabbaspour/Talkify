using TaskjooSite;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.Models.Contact;

namespace TaskjooSite.Infra.Data.Seeds;

public static class ContactInformationSeeds
{
    public static List<ContactInfo> ContactUsInformation { get; } =    
        new()
        {
            new()
            {
                Id = 1,
                CreatedDate = SeedStaticDateTime.Date,
                PhoneNumber = "09389595455",
                TimeToContact = "12:00",
            }
        };
}
