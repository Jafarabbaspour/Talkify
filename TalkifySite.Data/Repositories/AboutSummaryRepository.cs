using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.About;

namespace TalkifySite.Data.Repositories;

public class AboutSummaryRepository(TalkifySiteDbContext context):EfRepository<AboutSummary>(context),IAboutSummaryRepository
{
    
}