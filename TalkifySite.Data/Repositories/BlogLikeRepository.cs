using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Blog;

namespace TalkifySite.Data.Repositories;

public class BlogLikeRepository(TalkifySiteDbContext context) : EfRepository<BlogLike>(context), IBlogLikeRepository
{
    public async Task<Dictionary<int, (int Yes, int No)>> CountVotesAsync(List<int> blogIds) =>
        (await Context.Set<BlogLike>().Where(x => blogIds.Contains(x.BlogId))
            .GroupBy(x => x.BlogId)
            .Select(x => new { x.Key, Yes = x.Count(v => v.IsUseful), All = x.Count() })
            .ToListAsync())
        .ToDictionary(x => x.Key, x => (x.Yes, x.All - x.Yes));
}
