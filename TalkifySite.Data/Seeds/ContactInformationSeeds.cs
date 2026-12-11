using TalkifySite;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.Models.Contact;

namespace TalkifySite.Infra.Data.Seeds;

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
