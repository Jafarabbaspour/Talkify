namespace TalkifySite.Application.Statics;

/// <summary>Bound from the "Melli" section of appsettings.</summary>
public class MelliStatics
{
    /// <summary>The Base64 3DES key that Sadad gives with the merchant and terminal ids. Secret.</summary>
    public static string TerminalKey { get; set; } = string.Empty;
}
