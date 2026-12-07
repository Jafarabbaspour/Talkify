using TaskjooSite.Data.Context;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.About;

namespace TaskjooSite.Data.Repositories;

public class AboutRepository(TaskjooSiteDbContext context):EfRepository<About>(context),IAboutRepository
{
    
}