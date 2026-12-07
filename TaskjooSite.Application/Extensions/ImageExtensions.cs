using System.Drawing;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace TaskjooSite.Application.Extensions;

public static class ImageExtensions
{
    public const int ImageMinimumBytes = 512;

    public static bool IsImage(this IFormFile postedFile)
    {
        if (postedFile == null || postedFile.Length == 0)
            return false;

        var allowedMimeTypes = new[] { "image/jpg", "image/jpeg", "image/png", "image/x-png", "image/webp" };
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
    
        var contentType = postedFile.ContentType.ToLowerInvariant();
        var extension = Path.GetExtension(postedFile.FileName).ToLowerInvariant();

        // Check MIME type and extension
        if (!allowedMimeTypes.Contains(contentType) || !allowedExtensions.Contains(extension))
            return false;

        // Check minimum byte size
        const int ImageMinimumBytes = 512;
        if (postedFile.Length < ImageMinimumBytes)
            return false;

        try
        {
            using var memoryStream = new MemoryStream();
            postedFile.CopyTo(memoryStream);

            // Reset position
            memoryStream.Position = 0;

            // Optional: Check for embedded HTML/script to prevent disguised files
            byte[] buffer = new byte[ImageMinimumBytes];
            memoryStream.Read(buffer, 0, ImageMinimumBytes);
            string contentSample = System.Text.Encoding.UTF8.GetString(buffer);
            if (Regex.IsMatch(contentSample,
                    @"<script|<html|<head|<title|<body|<pre|<table|<a\s+href|<img|<plaintext|<cross\-domain\-policy",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Multiline))
            {
                return false;
            }

            // Reset position again for image validation
            memoryStream.Position = 0;

            // Attempt to create a Bitmap unless it's WebP (System.Drawing doesn't support WebP well)
            if (extension != ".webp")
            {
                using var img = new Bitmap(memoryStream);
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    
    public static bool IsSVG(this IFormFile postedFile, bool checkImage = true)
    {
        if (!checkImage) return true;
        //-------------------------------------------
        //  Check the image mime types
        //-------------------------------------------
        if (postedFile.ContentType.ToLower() != "image/svg+xml")
        {
            return false;
        }

        //-------------------------------------------
        //  Check the image extension
        //-------------------------------------------
        if (Path.GetExtension(postedFile.FileName).ToLower() != ".svg")
        {
            return false;
        }

        //-------------------------------------------
        //  Attempt to read the file and check the first bytes
        //-------------------------------------------
        try
        {
            if (!postedFile.OpenReadStream().CanRead)
            {
                return false;
            }

            //------------------------------------------
            //check whether the image size exceeding the limit or not
            //------------------------------------------ 
            if (postedFile.Length < ImageMinimumBytes)
            {
                return false;
            }

            byte[] buffer = new byte[ImageMinimumBytes];
            postedFile.OpenReadStream().Read(buffer, 0, ImageMinimumBytes);
            string content = System.Text.Encoding.UTF8.GetString(buffer);
            if (Regex.IsMatch(content,
                    @"<script|<html|<head|<title|<body|<pre|<table|<a\s+href|<img|<plaintext|<cross\-domain\-policy",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Multiline))
            {
                return false;
            }
        }
        catch (Exception)
        {
            return false;
        }

        return true;
    }
    public static bool IsIcon(this IFormFile postedFile, bool checkFileExtension = true)
    {
        if (!checkFileExtension) return true;
        return Path.GetExtension(postedFile.FileName)?.ToLower() == ".ico";
    }
}