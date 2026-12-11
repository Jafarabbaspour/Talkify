namespace TalkifySite.Application.Extensions;

/// <summary>
/// LIKE patterns for free-text filters. Text is written with Persian or Latin digits (and sometimes Arabic ي / ك),
/// while the search box may send any of them, so a filter matches both digit forms: Like(x, Latin(q)) || Like(x, Persian(q)).
/// </summary>
public static class SearchText
{
    public static string Latin(string text) => $"%{Fold(text)}%";

    public static string Persian(string text) =>
        $"%{new string(Fold(text).Select(c => c is >= '0' and <= '9' ? (char)('۰' + c - '0') : c).ToArray())}%";

    private static string Fold(string text)
    {
        var folded = text.Trim().Replace('ي', 'ی').Replace('ك', 'ک');
        return new string(folded.Select(c => c switch
        {
            >= '۰' and <= '۹' => (char)('0' + c - '۰'),
            >= '٠' and <= '٩' => (char)('0' + c - '٠'),
            _ => c
        }).ToArray());
    }
}
