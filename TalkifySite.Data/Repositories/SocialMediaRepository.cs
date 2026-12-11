using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.SocialMedia;

namespace TalkifySite.Data.Repositories;

public class SocialMediaRepository(TalkifySiteDbContext context):EfRepository<SocialMedia,byte>(context),ISocialMediaRepository
{
    
}