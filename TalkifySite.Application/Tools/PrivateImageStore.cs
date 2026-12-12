using TalkifySite.Domain.Shared;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace TalkifySite.Application.Tools;

/// <summary>Saves a user-uploaded chat picture as a fresh WebP in a private folder.</summary>
public static class PrivateImageStore
{
    public const long MaxImageBytes = 5 * 1024 * 1024;
    private const int MaxImageSide = 1600;
    public static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    /// <summary>Returns the new file name inside <paramref name="folder"/>.</summary>
    public static async Task<Result<string>> SaveAsWebpAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken)
    {
        if (file.Length <= 0 || file.Length > MaxImageBytes)
            return Result.Failure<string>("حجم تصویر باید کمتر از ۵ مگابایت باشد.");

        if (!AllowedExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
            return Result.Failure<string>("فقط تصویر JPG، PNG، WEBP یا GIF قابل ارسال است.");

        try
        {
            // decoding and re-encoding drops anything that is not pixel data (scripts, metadata, polyglots)
            await using var input = file.OpenReadStream();
            using var image = await Image.LoadAsync(input, cancellationToken);

            if (image.Width > MaxImageSide || image.Height > MaxImageSide)
                image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(MaxImageSide, MaxImageSide) }));

            image.Metadata.ExifProfile = null;

            Directory.CreateDirectory(folder);
            var name = $"{Guid.NewGuid():N}.webp";
            await image.SaveAsWebpAsync(Path.Combine(folder, name), new WebpEncoder { Quality = 82 }, cancellationToken);
            return name;
        }
        catch (UnknownImageFormatException)
        {
            return Result.Failure<string>("فایل انتخاب‌شده تصویر معتبر نیست.");
        }
        catch (InvalidImageContentException)
        {
            return Result.Failure<string>("فایل انتخاب‌شده تصویر معتبر نیست.");
        }
    }
}
