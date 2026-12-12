using TalkifySite.Domain.Shared;
using System.Globalization;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.ViewModels.Seo;

namespace TalkifySite.Application.Seo;

/// <summary>Page data of dynamic content, built the same way by the public views, the sitemap and the audit.</summary>
public static class SeoPageDataFactory
{
    public static string ContentPath(SeoContentType type, string slug) =>
        (type == SeoContentType.Guide ? "/help-desk/" : "/blog/") + slug;

    public static SeoPageData ToPageData(this SeoContentItem item) =>
        ForArticle(item.Type, item.Title, item.Slug, item.Summary, item.Category, item.Image);

    public static SeoPageData ForArticle(SeoContentType type, string title, string slug, string? summary,
        string? category, string? image, string? author = null)
    {
        var text = summary.ToPlainText();
        return new SeoPageData
        {
            ContentType = type,
            Path = ContentPath(type, slug),
            Title = title,
            Description = SeoRules.Shorten(text, SeoRules.MaxDescriptionLength),
            Image = string.IsNullOrWhiteSpace(image) ? null : FilePaths.BlogOriginalImage + image,
            ImageAlt = title,
            Author = author,
            Tokens = new() { ["title"] = title, ["summary"] = text, ["category"] = category }
        };
    }
}
