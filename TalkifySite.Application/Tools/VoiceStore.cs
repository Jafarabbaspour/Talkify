using TalkifySite.Domain.Shared;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Application.Tools;

/// <summary>Saves a recorded voice message in a private folder; the file is only ever played back, never run.</summary>
public static class VoiceStore
{
    public const long MaxBytes = 3 * 1024 * 1024;
    public const int MaxSeconds = 300;

    /// <summary>"App_Data/voices", outside wwwroot: files are served only by the access-checked actions.</summary>
    public static string Folder => Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "voices");

    public static string PathOf(string fileName) => Path.Combine(Folder, Path.GetFileName(fileName));

    public static void Delete(string? fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return;

        var path = PathOf(fileName);
        if (File.Exists(path))
            File.Delete(path);
    }

    /// <summary>Checks the file's real format (not its name) and returns the new file name inside <see cref="Folder"/>.</summary>
    public static async Task<Result<string>> SaveAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length <= 0 || file.Length > MaxBytes)
            return Result.Failure<string>("حجم پیام صوتی باید کمتر از ۳ مگابایت باشد.");

        var header = new byte[12];
        await using (var input = file.OpenReadStream())
            await input.ReadExactlyAsync(header, 0, (int)Math.Min(header.Length, file.Length), cancellationToken);

        var extension =
            header[0] == 0x1A && header[1] == 0x45 && header[2] == 0xDF && header[3] == 0xA3 ? ".webm"
            : header[0] == 'O' && header[1] == 'g' && header[2] == 'g' && header[3] == 'S' ? ".ogg"
            : header[4] == 'f' && header[5] == 't' && header[6] == 'y' && header[7] == 'p' ? ".m4a"
            : null;

        if (extension is null)
            return Result.Failure<string>("فرمت پیام صوتی معتبر نیست.");

        Directory.CreateDirectory(Folder);
        var name = Guid.NewGuid().ToString("N") + extension;
        await using (var output = File.Create(PathOf(name)))
            await file.CopyToAsync(output, cancellationToken);

        return name;
    }

    public static string ContentTypeOf(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
    {
        ".ogg" => "audio/ogg",
        ".m4a" => "audio/mp4",
        _ => "audio/webm"
    };

    public static int ClampSeconds(int? seconds) => Math.Clamp(seconds ?? 0, 1, MaxSeconds);
}
