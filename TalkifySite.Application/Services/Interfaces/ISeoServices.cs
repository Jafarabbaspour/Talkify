using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Seo;

namespace TalkifySite.Application.Services.Interfaces;

/// <summary>Where a request for an old or renamed address has to go.</summary>
public record SeoRoute(string? RedirectUrl, int StatusCode, string? RewritePath);

/// <summary>SEO of the public site. Reads from a cache that every admin save clears.</summary>
public interface ISeoService
{
    Task<SeoHeadViewModel> BuildHeadAsync(SeoPageData data, IReadOnlyDictionary<string, string> query,
        CancellationToken cancellationToken = default);

    Task<string> GetLanguageAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Redirects, renamed pages and duplicate forms of an address; null when the request goes on unchanged.
    /// </summary>
    Task<SeoRoute?> ResolveRouteAsync(string path, string queryString, CancellationToken cancellationToken = default);

    Task<string> GetRobotsTxtAsync(CancellationToken cancellationToken = default);

    /// <summary>Null when the sitemap is switched off.</summary>
    Task<string?> GetSitemapXmlAsync(CancellationToken cancellationToken = default);

    Task RegisterNotFoundAsync(string path, string? referrer, CancellationToken cancellationToken = default);
}

/// <summary>The admin side of the SEO module.</summary>
public interface ISeoAdminService
{
    Task<TModel> GetSectionAsync<TModel>(CancellationToken cancellationToken = default) where TModel : new();

    Task<Result> SaveGlobalAsync(SeoGlobalViewModel model, CancellationToken cancellationToken = default);
    Task<Result> SaveTemplatesAsync(SeoTemplatesViewModel model, CancellationToken cancellationToken = default);
    Task<Result> SaveTechnicalAsync(SeoTechnicalViewModel model, CancellationToken cancellationToken = default);
    Task<Result> SaveSitemapAsync(SeoSitemapViewModel model, CancellationToken cancellationToken = default);

    Task<SeoPageListViewModel> GetPagesAsync(string? search, string? filter,
        CancellationToken cancellationToken = default);

    /// <summary>Id 0 is a new row, optionally for a given address.</summary>
    Task<Result<SeoPageEditViewModel>> GetPageAsync(int id, string? path = null,
        CancellationToken cancellationToken = default);

    Task<Result> SavePageAsync(SeoPageEditViewModel model, CancellationToken cancellationToken = default);

    /// <summary>Fills what the edit form needs besides the posted fields, after a failed save.</summary>
    Task FillPreviewAsync(SeoPageEditViewModel model, CancellationToken cancellationToken = default);

    Task<Result> DeletePageAsync(int id, CancellationToken cancellationToken = default);

    Task<SeoRedirectsPageViewModel> GetRedirectsAsync(string? search, CancellationToken cancellationToken = default);
    Task<Result> SaveRedirectAsync(SeoRedirectViewModel model, CancellationToken cancellationToken = default);
    Task<Result> DeleteRedirectAsync(int id, CancellationToken cancellationToken = default);
    Task<Result> DeleteNotFoundAsync(int id, CancellationToken cancellationToken = default);

    Task<SeoAuditViewModel> AuditAsync(string? search, string? filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// A public address changed (a renamed article or page): the old one redirects (301) to the new one
    /// and the SEO row of the page moves with it.
    /// </summary>
    Task RegisterUrlChangeAsync(string oldPath, string newPath, CancellationToken cancellationToken = default);
}
