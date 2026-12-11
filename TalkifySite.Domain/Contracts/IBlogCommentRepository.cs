using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Blog;

namespace TalkifySite.Domain.Contracts;

public interface IBlogCommentRepository:IEfRepository<BlogComment>
{
    
}