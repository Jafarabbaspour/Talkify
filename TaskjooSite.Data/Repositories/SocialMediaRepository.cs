using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.SocialMedia;

namespace TaskjooSite.Data.Repositories;

public class SocialMediaRepository(TaskjooSiteDbContext context):EfRepository<SocialMedia,byte>(context),ISocialMediaRepository
{
    
}