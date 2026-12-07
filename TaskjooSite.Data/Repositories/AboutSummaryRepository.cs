using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.About;

namespace TaskjooSite.Data.Repositories;

public class AboutSummaryRepository(TaskjooSiteDbContext context):EfRepository<AboutSummary>(context),IAboutSummaryRepository
{
    
}