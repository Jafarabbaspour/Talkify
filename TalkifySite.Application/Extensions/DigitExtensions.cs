namespace TalkifySite.Application.Extensions;

public static class DigitExtensions
{
    /// <summary>Persian and Arabic-Indic digits to 0-9, for text typed in a Persian keyboard.</summary>
    public static string ToEnglishNumbers(this string value)
    {
        if (string.IsNullOrEmpty(value)) return value;

        return string.Create(value.Length, value, (span, text) =>
        {
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                span[i] = c is >= '۰' and <= '۹' ? (char)('0' + (c - '۰')) : c is >= '٠' and <= '٩' ? (char)('0' + (c - '٠')) : c;
            }
        });
    }
}
