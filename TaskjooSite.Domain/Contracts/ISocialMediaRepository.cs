using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.SocialMedia;

namespace TaskjooSite.Domain.Contracts;

public interface ISocialMediaRepository:IEfRepository<SocialMedia,byte>
{
    
}