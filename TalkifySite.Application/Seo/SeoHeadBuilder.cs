using TalkifySite.Domain.Models.Seo;
using TalkifySite.Domain.ViewModels.Seo;

namespace TalkifySite.Application.Seo;

/// <summary>Real facts about the business, read from the site's own tables for structured data.</summary>
public record SeoBusinessInfo(string? Phone, string? Email, string? Address, IReadOnlyList<string> SocialUrls);

/// <summary>
/// Turns settings, the admin's row for the address and what the view knows into the head of one page.
/// Order for every field: admin row, then the page (or its template), then the site default.
/// The page head, the sitemap and the audit all go through here.
/// </summary>
public static class SeoHeadBuilder
{
    /// <summary>Query keys that do not change what a page shows.</summary>
    private static readonly string[] TrackingKeys = ["gclid", "fbclid", "msclkid", "yclid", "takeentity"];

    public static SeoHeadViewModel Build(SeoSetting setting, SeoPage? row, SeoPageData data,
        SeoBusinessInfo business, IReadOnlyDictionary<string, string> query)
    {
        var path = SeoRules.NormalizePath(data.Path);
        var tokens = new Dictionary<string, string?>(data.Tokens) { ["site"] = setting.SiteName };

        var (pageTitle, pageDescription) = FromTemplates(setting, data, tokens);

        var name = First(row?.Title, pageTitle);
        var title = name is null
            ? First(setting.DefaultTitle, setting.SiteName)!
            // a title that already names the site is left alone
            : setting.SiteName.Length > 0 && name.Contains(setting.SiteName)
                ? name
                : SeoRules.FillTemplate(setting.TitleTemplate,
                    new Dictionary<string, string?> { ["title"] = name, ["site"] = setting.SiteName });

        var description = First(row?.Description, pageDescription, setting.DefaultDescription) ?? "";

        // paging and filters, read from the query string
        var pageNumber = 1;
        var filtered = false;
        foreach (var (key, value) in query)
        {
            var lower = key.ToLowerInvariant();
            if (value.Length == 0 || TrackingKeys.Contains(lower) || lower.StartsWith("utm_"))
                continue;

            if (lower == "page")
                pageNumber = int.TryParse(value, out var number) && number > 1 ? number : 1;
            // the sort menus always send their default value
            else if (!(lower == "sort" && (value is "0" or "1" ||
                                           value.Equals("newest", StringComparison.OrdinalIgnoreCase) ||
                                           value.Equals("recommended", StringComparison.OrdinalIgnoreCase))))
                filtered = true;
        }

        var index = !data.NoIndex && (row?.RobotsIndex ?? setting.DefaultRobotsIndex);
        var follow = row?.RobotsFollow ?? setting.DefaultRobotsFollow;
        var publicPath = First(row?.CustomSlug) ?? path;

        var canonical = !string.IsNullOrWhiteSpace(row?.CanonicalUrl)
            ? SeoRules.ToAbsoluteUrl(setting.SiteUrl, row.CanonicalUrl)
            : SeoRules.ToAbsoluteUrl(setting.SiteUrl, SeoRules.EncodePath(publicPath));

        if (filtered && setting.NoIndexFilteredPages)
        {
            index = false;
            follow = true;
            // no canonical: pointing a noindex page at another one sends two different signals
            canonical = null;
        }
        else if (pageNumber > 1)
        {
            // every page of a list is its own address
            canonical = SeoRules.ToAbsoluteUrl(setting.SiteUrl, SeoRules.EncodePath(publicPath)) + $"?Page={pageNumber}";
            title += $" (صفحه {pageNumber})";
            if (setting.NoIndexPaginatedPages)
            {
                index = false;
                follow = true;
            }
        }

        var image = First(row?.Image, data.Image, setting.DefaultImage);
        var isHome = path == "/";

        var head = new SeoHeadViewModel
        {
            Title = title,
            Description = description,
            Keywords = First(row?.Keywords, setting.DefaultKeywords),
            Canonical = canonical,
            Index = index,
            Follow = follow,
            SiteName = setting.SiteName,
            Locale = setting.Locale,
            OgTitle = First(row?.OgTitle, isHome ? setting.OgTitle : null, title)!,
            OgDescription = First(row?.OgDescription, isHome ? setting.OgDescription : null, description) ?? "",
            OgType = First(row?.OgType,
                data.ContentType is SeoContentType.Blog or SeoContentType.Guide ? "article" : null,
                setting.OgType, "website")!,
            Image = image is null ? null : SeoRules.ToAbsoluteUrl(setting.SiteUrl, image),
            ImageAlt = First(row?.ImageAlt, data.ImageAlt, title),
            TwitterCard = First(row?.TwitterCard, setting.TwitterCard, "summary")!,
            TwitterSite = setting.TwitterSite,
            Verifications = Verifications(setting)
        };

        AddStructuredData(head, setting, row, data, business, path, name);
        return head;
    }

    private static (string? Title, string? Description) FromTemplates(SeoSetting setting, SeoPageData data,
        IReadOnlyDictionary<string, string?> tokens)
    {
        if (data.ContentType is null)
            return (data.Title, data.Description);

        var (titleTemplate, descriptionTemplate) = data.ContentType switch
        {
            SeoContentType.Blog => (setting.BlogTitleTemplate, setting.BlogDescriptionTemplate),
            _ => (setting.GuideTitleTemplate, setting.GuideDescriptionTemplate)
        };

        var title = SeoRules.FillTemplate(titleTemplate, tokens);
        var description = SeoRules.Shorten(SeoRules.FillTemplate(descriptionTemplate, tokens),
            SeoRules.MaxDescriptionLength);

        return (First(title, data.Title), First(description, data.Description));
    }

    private static List<KeyValuePair<string, string>> Verifications(SeoSetting setting)
    {
        var list = new List<KeyValuePair<string, string>>();

        void Add(string name, string? token)
        {
            if (!string.IsNullOrWhiteSpace(token))
                list.Add(new(name, token.Trim()));
        }

        Add("google-site-verification", setting.GoogleVerification);
        Add("msvalidate.01", setting.BingVerification);
        Add("yandex-verification", setting.YandexVerification);
        list.AddRange(SeoRules.ParseVerifications(setting.OtherVerifications) ?? []);
        return list;
    }

    private static void AddStructuredData(SeoHeadViewModel head, SeoSetting setting, SeoPage? row, SeoPageData data,
        SeoBusinessInfo business, string path, string? name)
    {
        // a page kept out of search results carries no structured data
        if (!head.Index)
            return;

        string Url(string value) => SeoRules.ToAbsoluteUrl(setting.SiteUrl, value);

        var root = Url("/");
        var organizationId = root + "#organization";
        var graph = new List<Dictionary<string, object?>>();

        if (setting.EnableOrganizationSchema)
        {
            graph.Add(Node("Organization",
                ("@id", organizationId),
                ("name", First(setting.OrganizationName, setting.SiteName)),
                ("url", root),
                ("logo", string.IsNullOrWhiteSpace(setting.OrganizationLogo) ? null : Url(setting.OrganizationLogo)),
                ("telephone", First(business.Phone)),
                ("email", First(business.Email)),
                ("sameAs", business.SocialUrls.Count > 0 ? business.SocialUrls : null)));

            graph.Add(Node("WebSite",
                ("@id", root + "#website"),
                ("name", setting.SiteName),
                ("url", root),
                ("inLanguage", setting.Locale.Replace('_', '-')),
                ("publisher", Reference(organizationId))));
        }

        // only with a real address: a business without one must not be invented
        if (setting.EnableLocalBusinessSchema && path is "/" or "/contact" && First(business.Address) is { } street)
        {
            var hours = SeoRules.Lines(setting.OpeningHours).ToList();
            graph.Add(Node(First(setting.LocalBusinessType, "LocalBusiness")!,
                ("@id", root + "#localbusiness"),
                ("name", First(setting.OrganizationName, setting.SiteName)),
                ("url", root),
                ("image", head.Image),
                ("telephone", First(business.Phone)),
                ("address", Node("PostalAddress",
                    ("streetAddress", street),
                    ("addressLocality", First(setting.AddressLocality)),
                    ("addressRegion", First(setting.AddressRegion)),
                    ("postalCode", First(setting.PostalCode)),
                    ("addressCountry", First(setting.AddressCountry)))),
                ("geo", First(setting.GeoLatitude) is { } latitude && First(setting.GeoLongitude) is { } longitude
                    ? Node("GeoCoordinates", ("latitude", latitude), ("longitude", longitude))
                    : null),
                ("openingHours", hours.Count > 0 ? hours : null)));
        }

        if (setting.EnableBreadcrumbSchema && path != "/")
        {
            var trail = new List<SeoBreadcrumb> { new("خانه", "/") };
            if (data.Breadcrumbs.Count > 0)
                trail.AddRange(data.Breadcrumbs);
            else if (name is not null)
                trail.Add(new(name, path));

            if (trail.Count > 1)
                graph.Add(Node("BreadcrumbList", ("itemListElement", trail.Select((item, i) => Node("ListItem",
                    ("position", i + 1),
                    ("name", item.Name),
                    // the last item is the current page; Google allows it without an address
                    ("item", item.Path is null ? null : Url(item.Path)))).ToList())));
        }

        if (setting.EnableContentSchema && data.ContentType is { } type && head.Canonical is not null)
        {
            var publisher = setting.EnableOrganizationSchema ? Reference(organizationId) : null;

            graph.Add(Node("Article",
                ("headline", data.Title),
                ("description", head.Description),
                ("image", head.Image),
                ("author", First(data.Author) is { } author ? Node("Person", ("name", author)) : null),
                ("publisher", publisher),
                ("mainEntityOfPage", head.Canonical)));
        }

        if (graph.Count > 0)
            head.JsonLd.Add(SeoRules.ToJson(new Dictionary<string, object?>
            {
                ["@context"] = "https://schema.org",
                ["@graph"] = graph
            }));

        foreach (var custom in new[] { setting.CustomStructuredData, row?.StructuredData })
            if (SeoRules.SafeJsonLd(custom) is { } json)
                head.JsonLd.Add(json);
    }

    private static Dictionary<string, object?> Node(string type, params (string Key, object? Value)[] values)
    {
        var node = new Dictionary<string, object?> { ["@type"] = type };
        foreach (var (key, value) in values)
            if (value is not null)
                node[key] = value;

        return node;
    }

    private static Dictionary<string, object?> Reference(string id) => new() { ["@id"] = id };

    private static string? First(params string?[] values) =>
        values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim();
}
