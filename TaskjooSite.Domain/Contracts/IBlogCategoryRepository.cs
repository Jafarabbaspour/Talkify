using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.Blog;
using TaskjooSite.Domain.Models.SmsProvider;

namespace TaskjooSite.Domain.Contracts;

public interface IBlogCategoryRepository : IEfRepository<BlogCategory, byte>;