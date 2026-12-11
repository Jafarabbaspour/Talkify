using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.Blog;
using TalkifySite.Domain.Models.JobOpportunities;

namespace TalkifySite.Data.Repositories;

public class BlogCategoryRepository(TalkifySiteDbContext context):EfRepository<BlogCategory , byte>(context),IBlogCategoryRepository{}