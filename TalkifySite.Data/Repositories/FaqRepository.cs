using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Faq;
using TalkifySite.Data.Repositories.Generics;

namespace TalkifySite.Data.Repositories;

public class FaqRepository(TalkifySiteDbContext context) : EfRepository<Faq>(context), IFaqRepository
{
}