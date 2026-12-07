using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.Blog;

namespace TaskjooSite.Domain.Contracts;

public interface IBlogCommentRepository:IEfRepository<BlogComment>
{
    
}