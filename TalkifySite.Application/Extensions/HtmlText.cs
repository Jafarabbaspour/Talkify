using System.Net;
using System.Text.RegularExpressions;

namespace TalkifySite.Application.Extensions;

public static class HtmlText
{
    /// <summary>
    /// The page title is the only h1 of a page: an h1 typed in the rich editor is shown as an h2.
    /// </summary>
    public static string DemoteH1(this string? html) =>
        Regex.Replace(html ?? string.Empty, @"<(/?)h1(?=[\s/>])", "<$1h2", RegexOptions.IgnoreCase);

    /// <summary>the words of rich editor html, for places that show plain text (the result is not safe html)</summary>
    public static string ToPlainText(this string? html) =>
        string.IsNullOrEmpty(html)
            ? string.Empty
            : Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", " ")), @"\s+", " ").Trim();
}
