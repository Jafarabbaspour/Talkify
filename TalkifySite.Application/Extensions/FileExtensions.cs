using TalkifySite.Application.Converters;
using TalkifySite.Application.Statics;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Shared;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace TalkifySite.Application.Extensions;

public static class FileExtensions
{
    public static async Task<byte[]> GetBytes(this IFormFile formFile)
    {
        await using var memoryStream = new MemoryStream();
        await formFile.CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }

    #region Image

    
    // this extension method is modified . in here all uploaded images changes to .webp  + user can add only thumb image 
    public static async Task<Result<string>> AddImageToServer(
    this IFormFile image,
    string originalPath,
    int? width = default,
    int? height = default,
    string? thumbPath = null,
    string? suggestedFileName = null,
    string? deleteFileName = null,
    bool justForThumb = false,
    bool checkImageFormat = true)
{
        deleteFileName = Path.GetFileName(deleteFileName); // never outside the folder
    if (checkImageFormat)
    {
        if (image == null || !image.IsImage())
            return Result.Failure<string>(ErrorMessages.FileFormatError);
    }

    string fileExtension = Path.GetExtension(image.FileName).ToLower();
    bool isSvg = fileExtension == ".svg";
    
    string targetExtension = isSvg ? ".svg" : ".webp";

    if (string.IsNullOrEmpty(suggestedFileName))
        suggestedFileName = Guid.NewGuid().ToString();

    if (!isSvg)
    {
        suggestedFileName = suggestedFileName.ToLower()
            .Trim()
            .Replace(" ", "_")
            .Replace("/", "_")
            .Replace("%", "_")
            .Replace("?", "_")
            .Replace("#", "_")
            .Replace("+", "plus")
            .Replace(":", "")
            .Replace("\\", "_");
    }

    originalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", originalPath.TrimStart('/', '\\'));
    if (!Directory.Exists(originalPath))
        Directory.CreateDirectory(originalPath);

    if (!string.IsNullOrEmpty(thumbPath))
    {
        thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", thumbPath.TrimStart('/', '\\'));
        if (!Directory.Exists(thumbPath))
            Directory.CreateDirectory(thumbPath);
    }

    var finalName = suggestedFileName + targetExtension;
    
    while (File.Exists(Path.Combine(originalPath, finalName)))
    {
        suggestedFileName += new Random().Next(1, 10);
        finalName = suggestedFileName + targetExtension;
    }

    if (!string.IsNullOrEmpty(deleteFileName) && deleteFileName != FilePaths.DefaultImageName)
    {
        string delPath = Path.Combine(originalPath, deleteFileName);
        if (File.Exists(delPath)) File.Delete(delPath);

        if (!string.IsNullOrEmpty(thumbPath))
        {
            string delThumbPath = Path.Combine(thumbPath, deleteFileName);
            if (File.Exists(delThumbPath)) File.Delete(delThumbPath);
        }
    }

    if (!justForThumb)
    {
        string finalPath = Path.Combine(originalPath, finalName);

        if (isSvg)
        {
            await using var stream = new FileStream(finalPath, FileMode.Create);
            await image.CopyToAsync(stream);
        }
        else
        {
            using var img = await Image.LoadAsync(image.OpenReadStream());
            await using var stream = new FileStream(finalPath, FileMode.Create);
            await img.SaveAsync(stream, new WebpEncoder { FileFormat = WebpFileFormatType.Lossless });
        }
    }

    if (!isSvg && !string.IsNullOrEmpty(thumbPath) && width != null && height != null)
    {
        string thumbFinalPath = Path.Combine(thumbPath, finalName);

        using var thumbImg = await Image.LoadAsync(image.OpenReadStream());
        thumbImg.Mutate(x => x.Resize(width.Value, height.Value));

        await using var thumbStream = new FileStream(thumbFinalPath, FileMode.Create);
        await thumbImg.SaveAsync(thumbStream, new WebpEncoder
        {
            Quality = 70,
            FileFormat = WebpFileFormatType.Lossy
        });
    }

    return finalName;
}

    public static async Task<Result<string>> AddIconToServer(
        this IFormFile icon,
        string iconPath,
        string? suggestedFileName = null,
        string? deleteFileName = null,
        bool checkFormat = true)
    {
        deleteFileName = Path.GetFileName(deleteFileName); // never outside the folder
        // 1. Validate file
        if (checkFormat)
        {
            if (icon == null || icon.Length == 0)
                return Result.Failure<string>("File is empty.");

            if (!Path.GetExtension(icon.FileName).Equals(".ico", StringComparison.OrdinalIgnoreCase))
                return Result.Failure<string>("Only .ico files are allowed.");
        }

        // 2. Prepare folder
        iconPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", iconPath.TrimStart('/', '\\'));
        if (!Directory.Exists(iconPath))
            Directory.CreateDirectory(iconPath);

        // 3. Generate safe suggested file name
        if (string.IsNullOrEmpty(suggestedFileName))
            suggestedFileName = Guid.NewGuid().ToString();

        suggestedFileName = suggestedFileName
            .ToLower()
            .Trim()
            .Replace(" ", "_")
            .Replace("/", "_")
            .Replace("%", "_")
            .Replace("?", "_")
            .Replace("#", "_")
            .Replace("+", "plus")
            .Replace(":", "")
            .Replace("\\", "_");

        const string extension = ".ico";
        var finalName = suggestedFileName + extension;

        // Avoid conflicting file name
        while (File.Exists(Path.Combine(iconPath, finalName)))
        {
            suggestedFileName += new Random().Next(1, 10);
            finalName = suggestedFileName + extension;
        }

        // 4. Delete old icon if needed
        if (!string.IsNullOrEmpty(deleteFileName))
        {
            string delPath = Path.Combine(iconPath, deleteFileName);
            if (File.Exists(delPath))
                File.Delete(delPath);
        }

        // 5. Save new icon
        string savePath = Path.Combine(iconPath, finalName);

        await using (var fileStream = new FileStream(savePath, FileMode.Create))
        {
            await icon.CopyToAsync(fileStream);
        }

        return finalName;
    }

    
    public static async Task<Result<string>> AddSvgToServer(
        this IFormFile svg,
        string originalPath,
        string? suggestedFileName = null,
        string? deleteFileName = null,
        bool checkSvgFormat = true)
    {
        deleteFileName = Path.GetFileName(deleteFileName); // never outside the folder
        if (svg == null)
            return Result.Failure<string>(ErrorMessages.FileNotFound);

        if (checkSvgFormat && !svg.IsSvg())
            return Result.Failure<string>(ErrorMessages.FileFormatError);

        const string extension = ".svg";

        if (string.IsNullOrEmpty(suggestedFileName))
            suggestedFileName = Guid.NewGuid().ToString();

        suggestedFileName = suggestedFileName.ToLower()
            .Trim()
            .Replace(" ", "_")
            .Replace("/", "_")
            .Replace("%", "_")
            .Replace("?", "_")
            .Replace("#", "_")
            .Replace("+", "plus")
            .Replace(":", "")
            .Replace("\\", "_");

        originalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", originalPath.TrimStart('/', '\\'));
        if (!Directory.Exists(originalPath))
            Directory.CreateDirectory(originalPath);

        var finalName = suggestedFileName + extension;
        while (File.Exists(Path.Combine(originalPath, finalName)))
        {
            suggestedFileName += new Random().Next(1, 10);
            finalName = suggestedFileName + extension;
        }

        if (!string.IsNullOrEmpty(deleteFileName))
        {
            string delPath = Path.Combine(originalPath, deleteFileName);
            if (File.Exists(delPath))
                File.Delete(delPath);
        }

        string finalPath = Path.Combine(originalPath, finalName);
        await using (var stream = new FileStream(finalPath, FileMode.Create))
        {
            await svg.CopyToAsync(stream);
        }

        return finalName;
    }





    public static void DeleteImage(this string imageName, string originalPath, string? thumbPath)
    {
        if ((string.IsNullOrEmpty(imageName)) || imageName == FilePaths.DefaultImageName) return;
        originalPath = Directory.GetCurrentDirectory() + "/wwwroot" + originalPath;
        thumbPath = Directory.GetCurrentDirectory() + "/wwwroot" + thumbPath;

        if (File.Exists(originalPath + imageName))
            File.Delete(originalPath + imageName);

        if (string.IsNullOrEmpty(thumbPath)) return;
        if (File.Exists(thumbPath + imageName))
            File.Delete(thumbPath + imageName);
    }

    public static void DeleteImage(this string imageName, string originalPath)
    {
        if ((string.IsNullOrEmpty(imageName)) || imageName == FilePaths.DefaultImageName) return;
        originalPath = Directory.GetCurrentDirectory() + "/wwwroot" + originalPath;

        if (File.Exists(originalPath + imageName))
            File.Delete(originalPath + imageName);
    }

    public static async Task<StreamContent> ConvertIFormFileToStreamContent(this IFormFile file)
    {
        using (var memoryStream = new MemoryStream())
        {
            // Copy the contents of the IFormFile to the MemoryStream
            await file.CopyToAsync(memoryStream);

            // Reset the position of the MemoryStream to the beginning
            memoryStream.Position = 0;

            // Create a StreamContent object from the MemoryStream
            StreamContent streamContent = new StreamContent(memoryStream);

            // Optionally, set the content type of the StreamContent based on the IFormFile
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);

            return streamContent;
        }
    }

    #endregion

    #region File

    public static async Task<Result<string>> AddFilesToServer(this IFormFile file, string fileName, string originalPath,
        string deleteFileName = null, bool checkFileExtension = true, string customFolderPath = null)
    {
        deleteFileName = Path.GetFileName(deleteFileName); // never outside the folder
        if (file != null)
        {
            if (file.IsFile(checkFileExtension))
            {
                if (!string.IsNullOrEmpty(customFolderPath))
                {
                    if (!Directory.Exists(customFolderPath))
                        Directory.CreateDirectory(customFolderPath);

                    originalPath = Path.Combine(Directory.GetCurrentDirectory() + customFolderPath + originalPath);
                }
                else
                {
                    originalPath = Directory.GetCurrentDirectory() + "/wwwroot" + originalPath;
                }

                if (!Directory.Exists(originalPath))
                    Directory.CreateDirectory(originalPath);

                if (!string.IsNullOrEmpty(deleteFileName))
                {
                    if (!string.IsNullOrEmpty(customFolderPath))
                    {
                        if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), customFolderPath, originalPath, deleteFileName)))
                            File.Delete(Path.Combine(Directory.GetCurrentDirectory(), customFolderPath, originalPath, deleteFileName));
                    }
                    else
                    {
                        if (File.Exists(originalPath + deleteFileName))
                            File.Delete(originalPath + deleteFileName);
                    }
                }

                string finalPath = originalPath + fileName;

                await using var stream = new FileStream(finalPath, FileMode.Create);
                await file.CopyToAsync(stream);

                return fileName;   
            }
            
            return Result.Failure<string>(ErrorMessages.FileFormatError);
        }

        return Result.Failure<string>(ErrorMessages.FileNotFound);
    }
    
    public static bool IsArchiveFile(this IFormFile postedFile, bool checkFileExtension = true)
    {
        if (!checkFileExtension) return true;
        return Path.GetExtension(postedFile.FileName)?.ToLower() == ".rar" ||
               Path.GetExtension(postedFile.FileName)?.ToLower() == ".zip";
    }
        public static async Task<Result<string>> AddArchiveFilesToServer(this IFormFile file, string fileName, string originalPath,
        string deleteFileName = null, bool checkFileExtension = true, string customFolderPath = null)
    {
        deleteFileName = Path.GetFileName(deleteFileName); // never outside the folder
        if (file != null)
        {
            if (file.IsArchiveFile(checkFileExtension))
            {
                if (!string.IsNullOrEmpty(customFolderPath))
                {
                    if (!Directory.Exists(customFolderPath))
                        Directory.CreateDirectory(customFolderPath);

                    originalPath = Path.Combine(Directory.GetCurrentDirectory() + customFolderPath + originalPath);
                }
                else
                {
                    originalPath = Directory.GetCurrentDirectory() + "/wwwroot" + originalPath;
                }

                if (!Directory.Exists(originalPath))
                    Directory.CreateDirectory(originalPath);

                if (!string.IsNullOrEmpty(deleteFileName))
                {
                    if (!string.IsNullOrEmpty(customFolderPath))
                    {
                        if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), customFolderPath, originalPath, deleteFileName)))
                            File.Delete(Path.Combine(Directory.GetCurrentDirectory(), customFolderPath, originalPath, deleteFileName));
                    }
                    else
                    {
                        if (File.Exists(originalPath + deleteFileName))
                            File.Delete(originalPath + deleteFileName);
                    }
                }

                string finalPath = originalPath + fileName;

                await using var stream = new FileStream(finalPath, FileMode.Create);
                await file.CopyToAsync(stream);

                return fileName;   
            }
            
            return Result.Failure<string>(ErrorMessages.FileArchiveFormatError);
        }

        return Result.Failure<string>(ErrorMessages.FileNotFound);
    }

    public static void DeleteFile(this string fileName, string originalPath)
    {
        if (string.IsNullOrEmpty(fileName)) return;
        originalPath = Directory.GetCurrentDirectory() + "/wwwroot" + originalPath;

        if (File.Exists(originalPath + fileName))
        {
            File.Delete(originalPath + fileName);
        }
    }

    public static async Task<Result<string>> AddFilesToServerWithNoFormatChecker(this IFormFile file, string fileName,
        string originalPath)
    {
        originalPath = Directory.GetCurrentDirectory() + "/wwwroot" + originalPath;

        if (!Directory.Exists(originalPath))
            Directory.CreateDirectory(originalPath);

        string finalPath = originalPath + fileName;

        await using var stream = new FileStream(finalPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return fileName;
    }

    public static FileStream GetFileStream(this string path)
    {
        if (!File.Exists(path))
            return null;

        FileStream stream = File.OpenRead(path);

        return stream;
    }

    #endregion
    public static bool IsSvg(this IFormFile postedFile, bool checkFileExtension = true)
    {
        if (!checkFileExtension) return true;
        return Path.GetExtension(postedFile.FileName)?.ToLower() == ".svg";
    }

    #region Video

    public static async Task AddVideoToServer(this IFormFile video, string fileName, string originalPath,
        string deleteFileName = null, bool checkFileExtension = true)
    {
        deleteFileName = Path.GetFileName(deleteFileName); // never outside the folder
        if (video != null && video.IsVideo())
        {
            originalPath = Directory.GetCurrentDirectory() + "/wwwroot" + originalPath;

            if (!Directory.Exists(originalPath))
                Directory.CreateDirectory(originalPath);

            if (!string.IsNullOrEmpty(deleteFileName))
            {
                if (File.Exists(originalPath + deleteFileName))
                {
                    File.Delete(originalPath + deleteFileName);
                }
            }

            if (!Directory.Exists(originalPath))
                Directory.CreateDirectory(originalPath);

            string finalPath = originalPath + fileName;

            await using var stream = new FileStream(finalPath, FileMode.Create);
            await video.CopyToAsync(stream);
        }
    }

    #endregion

    public static bool IsFile(this IFormFile postedFile, bool checkFileExtension = true)
    {
        if (!checkFileExtension) return true;
        return Path.GetExtension(postedFile.FileName)?.ToLower() == ".rar" ||
               Path.GetExtension(postedFile.FileName)?.ToLower() == ".zip" ||
               Path.GetExtension(postedFile.FileName)?.ToLower() == ".pdf";
    }
}