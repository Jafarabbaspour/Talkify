using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Blog;
using TalkifySite.Data.Repositories.Generics;

namespace TalkifySite.Data.Repositories;

public class BlogTagRepository(TalkifySiteDbContext context) : EfRepository<BlogTag>(context), IBlogTagRepository{}