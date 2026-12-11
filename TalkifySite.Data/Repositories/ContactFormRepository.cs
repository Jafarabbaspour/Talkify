using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.Contact;

namespace TalkifySite.Data.Repositories;

public class ContactFormRepository(TalkifySiteDbContext context):EfRepository<ContactForm>(context),IContactFormRepository
{
    
}