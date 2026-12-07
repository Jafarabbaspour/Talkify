using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.Blog;
using TaskjooSite.Domain.Models.JobOpportunities;

namespace TaskjooSite.Data.Repositories;

public class BlogCategoryRepository(TaskjooSiteDbContext context):EfRepository<BlogCategory , byte>(context),IBlogCategoryRepository{}