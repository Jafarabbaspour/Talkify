using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Blog;
using TalkifySite.Domain.Models.Seo;
using TalkifySite.Domain.ViewModels.Seo;
using Microsoft.EntityFrameworkCore;

namespace TalkifySite.Data.Repositories;

public class SeoSettingRepository(TalkifySiteDbContext context)
    : EfRepository<SeoSetting>(context), ISeoSettingRepository;

public class SeoPageRepository(TalkifySiteDbContext context)
    : EfRepository<SeoPage>(context), ISeoPageRepository;

public class SeoRedirectRepository(TalkifySiteDbContext context)
    : EfRepository<SeoRedirect>(context), ISeoRedirectRepository
{
    public async Task RegisterHitAsync(int id, CancellationToken cancellationToken = default) =>
        await DbSet.Where(x => x.Id == id).ExecuteUpdateAsync(s => s
            .SetProperty(x => x.HitCount, x => x.HitCount + 1)
            .SetProperty(x => x.LastHitDate, DateTime.Now), cancellationToken);
}

public class SeoNotFoundLogRepository(TalkifySiteDbContext context)
    : EfRepository<SeoNotFoundLog>(context), ISeoNotFoundLogRepository
{
    // shortcut: scanners can fill the table with junk paths; past this size only known paths are counted.
    // add pruning of old rows if real broken links start to be missed.
    private const int MaxRows = 2000;

    public async Task RegisterAsync(string path, string? referrer, CancellationToken cancellationToken = default)
    {
        var updated = await DbSet.Where(x => x.Path == path).ExecuteUpdateAsync(s => s
            .SetProperty(x => x.HitCount, x => x.HitCount + 1)
            .SetProperty(x => x.LastHitDate, DateTime.Now)
            .SetProperty(x => x.Referrer, x => referrer ?? x.Referrer), cancellationToken);

        if (updated > 0 || await DbSet.CountAsync(cancellationToken) >= MaxRows)
            return;

        var row = new SeoNotFoundLog { Path = path, Referrer = referrer };
        DbSet.Add(row);
        try
        {
            await Context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // another request added the same path first (unique index); one hit less is fine
            Context.Entry(row).State = EntityState.Detached;
        }
    }

    public Task<List<SeoNotFoundLog>> GetTopAsync(int count, CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking().OrderByDescending(x => x.HitCount).ThenByDescending(x => x.LastHitDate)
            .Take(count).ToListAsync(cancellationToken);
}

public class SeoContentRepository(TalkifySiteDbContext context) : ISeoContentRepository
{
    public Task<List<SeoContentItem>> GetPublishedAsync(SeoContentType type, int maxCount,
        CancellationToken cancellationToken = default)
    {
        var blogType = type == SeoContentType.Guide ? BlogType.UserGuide : BlogType.Article;

        return context.Blogs
            .Where(x => !x.IsDeleted && x.BlogType == blogType)
            .OrderByDescending(x => x.CreatedDate)
            .Select(x => new SeoContentItem
            {
                Type = type, Title = x.Title, Slug = x.Slug, Summary = x.ShortDescription, Image = x.Image,
                Category = x.Category.Title
            })
            .AsNoTracking()
            .Take(maxCount)
            .ToListAsync(cancellationToken);
    }
}
