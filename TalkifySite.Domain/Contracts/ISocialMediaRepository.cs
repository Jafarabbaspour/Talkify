using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.SocialMedia;

namespace TalkifySite.Domain.Contracts;

public interface ISocialMediaRepository:IEfRepository<SocialMedia,byte>
{
    
}