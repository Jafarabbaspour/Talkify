using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;

using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.Contact;

namespace TaskjooSite.Data.Repositories;

public class ContactInformationRepository(TaskjooSiteDbContext context):EfRepository<ContactInfo>(context),IContactInformationRepository
{
    
}