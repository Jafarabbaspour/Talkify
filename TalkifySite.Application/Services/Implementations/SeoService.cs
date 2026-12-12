using System.Text;
using TalkifySite.Domain.Shared;
using System.Xml.Linq;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Seo;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Seo;
using TalkifySite.Domain.ViewModels.Seo;

namespace TalkifySite.Application.Services.Implementations;

public class SeoService(
    SeoCache seoCache,
    ISeoContentRepository contentRepository,
    ISeoRedirectRepository redirectRepository,
    ISeoNotFoundLogRepository notFoundRepository) : ISeoService
{
    // the limit of one sitemap file.
    // shortcut: later content is left out; switch to a sitemap index when the site gets near it.
    private const int MaxSitemapUrls = 50_000;

    private static readonly Dictionary<string, string> NoQuery = [];

    private static readonly string[] ContentPrefixes = ["/blog/", "/help-desk/"];

    public async Task<SeoHeadViewModel> BuildHeadAsync(SeoPageData data, IReadOnlyDictionary<string, string> query,
        CancellationToken cancellationToken = default)
    {
        var snapshot = await seoCache.GetAsync(cancellationToken);
        var row = snapshot.Pages.GetValueOrDefault(SeoRules.NormalizePath(data.Path));

        return SeoHeadBuilder.Build(snapshot.Setting, row, data, snapshot.Business, query);
    }

    public async Task<string> GetLanguageAsync(CancellationToken cancellationToken = default) =>
        (await seoCache.GetAsync(cancellationToken)).Setting.Language;

    #region Routing

    public async Task<SeoRoute?> ResolveRouteAsync(string path, string queryString,
        CancellationToken cancellationToken = default)
    {
        if (SeoRules.IsProtectedPath(path))
            return null;

        var snapshot = await seoCache.GetAsync(cancellationToken);
        var normalized = SeoRules.NormalizePath(path);

        if (snapshot.Redirects.TryGetValue(normalized, out var redirect))
        {
            await redirectRepository.RegisterHitAsync(redirect.Id, cancellationToken);
            return new SeoRoute(Location(redirect.ToUrl, queryString), redirect.StatusCode, null);
        }

        if (snapshot.Pages.TryGetValue(normalized, out var page) && !string.IsNullOrEmpty(page.CustomSlug))
            return new SeoRoute(Location(page.CustomSlug, queryString), 301, null);

        // one address per page: no trailing slash, and the main page only at "/"
        var duplicate = normalized is "/home" or "/home/index"
            ? "/"
            : path.Length > 1 && path.EndsWith('/') ? "/" + path.Trim('/') : null;

        if (duplicate is not null)
            return new SeoRoute(Location(duplicate, queryString), 301, null);

        return snapshot.CustomSlugs.TryGetValue(normalized, out var renamed)
            ? new SeoRoute(null, 200, renamed.Path)
            : null;
    }

    /// <summary>An encoded Location header; the query of the request is kept unless the target has its own.</summary>
    private static string Location(string target, string queryString)
    {
        if (SeoRules.IsHttpUrl(target))
        {
            var absolute = new Uri(target).AbsoluteUri;
            return target.Contains('?') ? absolute : absolute + queryString;
        }

        if (target.IndexOfAny(['?', '#']) < 0)
            return SeoRules.EncodePath(target) + queryString;

        var uri = new Uri(new Uri("http://site.invalid"), target);
        return uri.PathAndQuery + uri.Fragment;
    }

    #endregion

    #region Robots and sitemap

    public async Task<string> GetRobotsTxtAsync(CancellationToken cancellationToken = default)
    {
        var setting = (await seoCache.GetAsync(cancellationToken)).Setting;
        var text = new StringBuilder(setting.RobotsTxt.Replace("\r\n", "\n").TrimEnd()).Append('\n');

        if (setting.SitemapEnabled && !SeoRules.Lines(setting.RobotsTxt)
                .Any(x => x.StartsWith("Sitemap:", StringComparison.OrdinalIgnoreCase)))
            text.Append("\nSitemap: ").Append(SeoRules.ToAbsoluteUrl(setting.SiteUrl, "/sitemap.xml")).Append('\n');

        return text.ToString();
    }

    public async Task<string?> GetSitemapXmlAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await seoCache.GetAsync(cancellationToken);
        var setting = snapshot.Setting;

        if (!setting.SitemapEnabled)
            return null;

        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        XNamespace imageNs = "http://www.google.com/schemas/sitemap-image/1.1";
        var root = new XElement(ns + "urlset", new XAttribute(XNamespace.Xmlns + "image", imageNs));
        var seen = new HashSet<string>(StringComparer.Ordinal);

        void Add(SeoPageData data, SeoPage? row)
        {
            var path = SeoRules.NormalizePath(data.Path);
            if (seen.Count >= MaxSitemapUrls || row is { IncludeInSitemap: false } ||
                SeoRules.IsExcluded(row?.CustomSlug ?? path, setting.SitemapExcludedPaths) ||
                snapshot.Redirects.ContainsKey(path))
                return;

            var head = SeoHeadBuilder.Build(setting, row, data, snapshot.Business, NoQuery);
            var own = SeoRules.ToAbsoluteUrl(setting.SiteUrl, SeoRules.EncodePath(row?.CustomSlug ?? path));

            // only addresses that may be indexed and are their own canonical
            if (!head.Index || head.Canonical != own || !seen.Add(own))
                return;

            var url = new XElement(ns + "url", new XElement(ns + "loc", own));
            if (setting.SitemapIncludeImages && (data.Image is not null || row?.Image is not null) &&
                head.Image is not null)
                url.Add(new XElement(imageNs + "image", new XElement(imageNs + "loc", head.Image)));

            root.Add(url);
        }

        // no lastmod: the content tables keep no update date, and a made-up one is worse than none
        if (setting.SitemapIncludePages)
            foreach (var page in snapshot.Pages.Values
                         .Where(x => x.IsSystem || !ContentPrefixes.Any(p => x.Path.StartsWith(p)))
                         .OrderBy(x => x.Path))
                Add(new SeoPageData { Path = page.Path }, page);

        var types = new (bool Include, SeoContentType Type)[]
        {
            (setting.SitemapIncludeBlogs, SeoContentType.Blog),
            (setting.SitemapIncludeGuides, SeoContentType.Guide)
        };

        foreach (var (include, type) in types)
        {
            if (!include || seen.Count >= MaxSitemapUrls)
                continue;

            foreach (var item in await contentRepository.GetPublishedAsync(type, MaxSitemapUrls - seen.Count,
                         cancellationToken))
            {
                var data = item.ToPageData();
                Add(data, snapshot.Pages.GetValueOrDefault(SeoRules.NormalizePath(data.Path)));
            }
        }

        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root;
    }

    #endregion

    #region Broken addresses

    public async Task RegisterNotFoundAsync(string path, string? referrer,
        CancellationToken cancellationToken = default)
    {
        if (path.Length is 0 or > 450)
            return;

        await notFoundRepository.RegisterAsync(path.ToLowerInvariant(),
            string.IsNullOrWhiteSpace(referrer) ? null : referrer[..Math.Min(referrer.Length, 600)],
            cancellationToken);
    }

    #endregion
}
