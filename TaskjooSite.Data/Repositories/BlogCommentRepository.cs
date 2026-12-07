using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.Blog;
using TaskjooSite.Data.Repositories.Generics;

namespace TaskjooSite.Data.Repositories;

public class BlogCommentRepository(TaskjooSiteDbContext context) : EfRepository<BlogComment>(context), IBlogCommentRepository{}