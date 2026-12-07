using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.Faq;
using TaskjooSite.Data.Repositories.Generics;

namespace TaskjooSite.Data.Repositories;

public class FaqRepository(TaskjooSiteDbContext context) : EfRepository<Faq>(context), IFaqRepository
{
}