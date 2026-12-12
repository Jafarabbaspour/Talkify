using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Text.Unicode;

namespace TalkifySite.Application.Seo;

/// <summary>The SEO rules with no database and no request in them.</summary>
public static partial class SeoRules
{
    public const int MinTitleLength = 30;
    public const int MaxTitleLength = 60;
    public const int MinDescriptionLength = 70;
    public const int MaxDescriptionLength = 160;

    // Persian stays readable; < > & are still escaped, so the text cannot close its script tag
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    /// <summary>
    /// Addresses the SEO module must never redirect or take over: panels, sign-in, the files of the site
    /// and the module's own endpoints. A wrong rule there could lock the admin out.
    /// </summary>
    private static readonly string[] ProtectedPrefixes =
    [
        "/admin", "/userpanel", "/hubs", "/assets", "/talkify", "/site", "/common", "/content", "/js", "/css",
        "/lib", "/support-chat", "/error", "/not-found", "/account", "/login", "/register", "/logout",
        "/confirm-otp", "/resend-otp", "/captcha", "/subscribe", "/payment", "/start-pay", "/m", "/r",
        "/robots.txt", "/sitemap.xml", "/favicon.ico", "/uploads"
    ];

    // first segments the site's own routes use: a renamed page must not take one of them
    private static readonly string[] RouteSegments =
    [
        "about", "contact", "faq", "rules", "privacy", "features", "use-cases", "pricing", "blog", "help-desk",
        "home", "helpdesk", "w", "supportchat"
    ];

    public static string NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return "/";

        path = path.Trim();
        var cut = path.IndexOfAny(['?', '#']);
        if (cut >= 0)
            path = path[..cut];

        path = "/" + path.Trim('/');
        return path.ToLowerInvariant();
    }

    public static bool IsProtectedPath(string path)
    {
        path = NormalizePath(path);
        return ProtectedPrefixes.Any(x => path == x || path.StartsWith(x + "/", StringComparison.Ordinal));
    }

    public static bool IsValidCustomSlug(string slug) =>
        slug.Length is > 1 and <= 200 && CustomSlugPattern().IsMatch(slug) && !IsProtectedPath(slug) &&
        !RouteSegments.Contains(slug.Split('/')[1]);

    /// <summary>A site path ("/x", not "//host") or an absolute http(s) address.</summary>
    public static bool IsValidTarget(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || url.Any(char.IsControl) || url.Contains('\\'))
            return false;

        return url.StartsWith('/') ? !url.StartsWith("//") : IsHttpUrl(url);
    }

    public static bool IsHttpUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Host.Length > 0 &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    /// <summary>The percent-encoded form of a decoded site path.</summary>
    public static string EncodePath(string path) =>
        string.Join('/', path.Split('/').Select(Uri.EscapeDataString));

    /// <summary>A site path or an absolute url, made absolute and encoded. Safe for headers.</summary>
    public static string ToAbsoluteUrl(string siteUrl, string pathOrUrl)
    {
        if (IsHttpUrl(pathOrUrl))
            return new Uri(pathOrUrl).AbsoluteUri;

        return new Uri(siteUrl.TrimEnd('/') + "/" + pathOrUrl.TrimStart('/')).AbsoluteUri;
    }

    /// <summary>
    /// Replaces {name} placeholders. Unknown or empty ones disappear together with the punctuation they leave behind.
    /// </summary>
    public static string FillTemplate(string? template, IReadOnlyDictionary<string, string?> tokens)
    {
        if (string.IsNullOrWhiteSpace(template))
            return string.Empty;

        var text = PlaceholderPattern().Replace(template,
            match => tokens.TryGetValue(match.Groups[1].Value, out var value) ? value?.Trim() ?? "" : "");

        text = SpacesPattern().Replace(text, " ");
        return text.Trim(' ', '|', '-', '،', ',', '·', ':');
    }

    /// <summary>Cuts generated text at a word, so it is not chopped by the search engine.</summary>
    public static string Shorten(string? text, int maxLength)
    {
        text = SpacesPattern().Replace(text ?? "", " ").Trim();
        if (text.Length <= maxLength)
            return text;

        var cut = text.LastIndexOf(' ', maxLength - 1);
        return text[..(cut > maxLength / 2 ? cut : maxLength - 1)].TrimEnd(' ', '،', ',', '.') + "…";
    }

    /// <summary>
    /// Null when the text is a usable JSON-LD document (an object or a list of objects, each with @type or @graph).
    /// </summary>
    public static string? ValidateJsonLd(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        JsonNode? node;
        try
        {
            node = JsonNode.Parse(json);
        }
        catch (JsonException e)
        {
            return $"JSON نامعتبر است (خط {e.LineNumber + 1}). متن را بدون تگ script وارد کنید.";
        }

        var items = node is JsonArray array ? array.ToList() : [node];
        return items.Count > 0 && items.All(x => x is JsonObject o && (o.ContainsKey("@type") || o.ContainsKey("@graph")))
            ? null
            : "داده‌ی ساختاریافته باید شیء (یا آرایه‌ای از اشیاء) دارای ‎@type‎ یا ‎@graph‎ باشد.";
    }

    /// <summary>Rewrites stored JSON-LD with the safe encoder; null when it is empty or invalid.</summary>
    public static string? SafeJsonLd(string? json) =>
        string.IsNullOrWhiteSpace(json) || ValidateJsonLd(json) is not null
            ? null
            : JsonNode.Parse(json)!.ToJsonString(JsonOptions);

    public static string ToJson(object value) => JsonSerializer.Serialize(value, JsonOptions);

    /// <summary>One pattern per line; a trailing * matches everything that starts with the rest.</summary>
    public static bool IsExcluded(string path, string? patterns)
    {
        path = NormalizePath(path);

        return Lines(patterns).Any(line =>
        {
            if (!line.EndsWith('*'))
                return path == NormalizePath(line);

            var start = "/" + line.TrimEnd('*').TrimStart('/').ToLowerInvariant();
            return path.StartsWith(start, StringComparison.Ordinal);
        });
    }

    public static IEnumerable<string> Lines(string? text) =>
        (text ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>"name=token" lines of the extra verification tags. Null when a line is malformed.</summary>
    public static List<KeyValuePair<string, string>>? ParseVerifications(string? text)
    {
        var result = new List<KeyValuePair<string, string>>();
        foreach (var line in Lines(text))
        {
            var match = VerificationLinePattern().Match(line);
            if (!match.Success)
                return null;

            result.Add(new(match.Groups[1].Value, match.Groups[2].Value));
        }

        return result;
    }

    public static bool IsVerificationToken(string token) => VerificationTokenPattern().IsMatch(token);

    /// <summary>A robots.txt that shuts every crawler out of the whole site.</summary>
    public static bool BlocksWholeSite(string? robots)
    {
        var appliesToAll = false;
        var lastWasAgent = false;
        foreach (var line in Lines(robots).Where(x => !x.StartsWith('#')))
        {
            var parts = line.Split(':', 2, StringSplitOptions.TrimEntries);
            if (parts.Length < 2)
                continue;

            if (parts[0].Equals("User-agent", StringComparison.OrdinalIgnoreCase))
            {
                appliesToAll = (lastWasAgent && appliesToAll) || parts[1] == "*";
                lastWasAgent = true;
                continue;
            }

            lastWasAgent = false;
            if (appliesToAll && parts[0].Equals("Disallow", StringComparison.OrdinalIgnoreCase) && parts[1] == "/")
                return true;
        }

        return false;
    }

    [GeneratedRegex(@"\{([a-zA-Z]+)\}")]
    private static partial Regex PlaceholderPattern();

    [GeneratedRegex(@"\s+")]
    private static partial Regex SpacesPattern();

    [GeneratedRegex(@"^(/[\p{L}\p{Nd}\p{M}\-_]+)+$")]
    private static partial Regex CustomSlugPattern();

    [GeneratedRegex(@"^([A-Za-z0-9_.:\-]{1,60})\s*=\s*([A-Za-z0-9_.:\-=+/]{1,200})$")]
    private static partial Regex VerificationLinePattern();

    [GeneratedRegex(@"^[A-Za-z0-9_.:\-=+/]{1,200}$")]
    private static partial Regex VerificationTokenPattern();
}
