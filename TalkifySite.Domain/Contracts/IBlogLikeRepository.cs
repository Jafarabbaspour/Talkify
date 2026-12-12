using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Blog;

namespace TalkifySite.Domain.Contracts;

public interface IBlogLikeRepository:IEfRepository<BlogLike>
{
    Task<Dictionary<int, (int Yes, int No)>> CountVotesAsync(List<int> blogIds);
    
}
