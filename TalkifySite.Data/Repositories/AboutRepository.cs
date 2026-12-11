using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.About;

namespace TalkifySite.Data.Repositories;

public class AboutRepository(TalkifySiteDbContext context):EfRepository<About>(context),IAboutRepository
{
    
}