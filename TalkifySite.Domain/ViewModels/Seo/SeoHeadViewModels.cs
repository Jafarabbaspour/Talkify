namespace TalkifySite.Domain.ViewModels.Seo;

/// <summary>What a view knows about the page it renders. Admin settings are applied on top of it.</summary>
public class SeoPageData
{
    /// <summary>The one real address of the page, e.g. "/about". Empty: the requested path.</summary>
    public string? Path { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Image { get; set; }
    public string? ImageAlt { get; set; }

    /// <summary>Set for ads, articles, news and guides: their title and description come from templates.</summary>
    public SeoContentType? ContentType { get; set; }

    /// <summary>Template placeholders, without braces.</summary>
    public Dictionary<string, string?> Tokens { get; set; } = [];

    /// <summary>The visible breadcrumb of the page, without the main page.</summary>
    public List<SeoBreadcrumb> Breadcrumbs { get; set; } = [];

    public string? Author { get; set; }

    /// <summary>Sale price of an ad in toman; null when there is none.</summary>
    public decimal? SalePriceToman { get; set; }

    /// <summary>The page itself never belongs in search results.</summary>
    public bool NoIndex { get; set; }
}

public record SeoBreadcrumb(string Name, string? Path);

/// <summary>Everything the layout writes into the head: exactly one value per tag.</summary>
public class SeoHeadViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Keywords { get; set; }
    public string? Canonical { get; set; }
    public bool Index { get; set; } = true;
    public bool Follow { get; set; } = true;
    public string Robots => $"{(Index ? "index" : "noindex")}, {(Follow ? "follow" : "nofollow")}";
    public string SiteName { get; set; } = string.Empty;
    public string Locale { get; set; } = string.Empty;
    public string OgTitle { get; set; } = string.Empty;
    public string OgDescription { get; set; } = string.Empty;
    public string OgType { get; set; } = "website";
    public string? Image { get; set; }
    public string? ImageAlt { get; set; }
    public string TwitterCard { get; set; } = "summary";
    public string? TwitterSite { get; set; }

    /// <summary>name / content pairs.</summary>
    public List<KeyValuePair<string, string>> Verifications { get; set; } = [];

    /// <summary>Ready, safely encoded JSON-LD documents.</summary>
    public List<string> JsonLd { get; set; } = [];
}
