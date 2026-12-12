using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Seo;
using TalkifySite.Domain.ViewModels.Seo;

namespace TalkifySite.Domain.Contracts;

public interface ISeoSettingRepository : IEfRepository<SeoSetting>;

public interface ISeoPageRepository : IEfRepository<SeoPage>;

public interface ISeoRedirectRepository : IEfRepository<SeoRedirect>
{
    Task RegisterHitAsync(int id, CancellationToken cancellationToken = default);
}

public interface ISeoNotFoundLogRepository : IEfRepository<SeoNotFoundLog>
{
    /// <summary>Counts one more 404 of this path; new paths stop being added when the table is full.</summary>
    Task RegisterAsync(string path, string? referrer, CancellationToken cancellationToken = default);

    Task<List<SeoNotFoundLog>> GetTopAsync(int count, CancellationToken cancellationToken = default);
}

/// <summary>Read-only view of the published content of the site.</summary>
public interface ISeoContentRepository
{
    Task<List<SeoContentItem>> GetPublishedAsync(SeoContentType type, int maxCount,
        CancellationToken cancellationToken = default);
}
