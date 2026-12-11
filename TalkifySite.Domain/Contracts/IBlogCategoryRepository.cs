using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Blog;
using TalkifySite.Domain.Models.SmsProvider;

namespace TalkifySite.Domain.Contracts;

public interface IBlogCategoryRepository : IEfRepository<BlogCategory, byte>;