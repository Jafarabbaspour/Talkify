using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Seo;
using Microsoft.Extensions.Caching.Memory;

namespace TalkifySite.Application.Seo;

public record SeoSnapshot(
    SeoSetting Setting,
    IReadOnlyDictionary<string, SeoPage> Pages,
    IReadOnlyDictionary<string, SeoPage> CustomSlugs,
    IReadOnlyDictionary<string, SeoRedirect> Redirects,
    SeoBusinessInfo Business);

/// <summary>
/// Everything a public request needs, read once. SEO saves clear it, so they show at once. The expiry covers
/// edits made in other modules (contact information, social links).
/// shortcut: in memory, per server; with more than one server use a shared invalidation.
/// </summary>
public class SeoCache(
    IMemoryCache cache,
    ISeoSettingRepository settingRepository,
    ISeoPageRepository pageRepository,
    ISeoRedirectRepository redirectRepository,
    IContactInformationRepository contactRepository,
    ISocialMediaRepository socialMediaRepository)
{
    private const string Key = "seo-snapshot";

    public async Task<SeoSnapshot> GetAsync(CancellationToken cancellationToken = default)
    {
        if (cache.TryGetValue(Key, out SeoSnapshot? snapshot) && snapshot is not null)
            return snapshot;

        var setting = await settingRepository.FirstOrDefaultAsync(x => x.Id == 1, cancellationToken: cancellationToken)
                      ?? throw new InvalidOperationException("The SEO settings row is missing; apply the migrations.");
        var pages = await pageRepository.GetAllAsync(x => !x.IsDeleted, cancellationToken);
        var redirects = await redirectRepository.GetAllAsync(x => !x.IsDeleted && x.IsActive, cancellationToken);
        var contact = await contactRepository.FirstOrDefaultAsync(x => !x.IsDeleted,
            cancellationToken: cancellationToken);
        var social = await socialMediaRepository.GetAllAsync(x => !x.IsDeleted, cancellationToken);

        snapshot = new SeoSnapshot(
            setting,
            pages.ToDictionary(x => x.Path, StringComparer.OrdinalIgnoreCase),
            pages.Where(x => !string.IsNullOrEmpty(x.CustomSlug))
                .ToDictionary(x => x.CustomSlug!, StringComparer.OrdinalIgnoreCase),
            redirects.ToDictionary(x => x.FromPath, StringComparer.OrdinalIgnoreCase),
            new SeoBusinessInfo(contact?.PhoneNumber, contact?.Email, contact?.Address,
                social.Select(x => x.Url).Where(SeoRules.IsHttpUrl).ToList()));

        cache.Set(Key, snapshot, TimeSpan.FromMinutes(5));
        return snapshot;
    }

    public void Clear() => cache.Remove(Key);
}
