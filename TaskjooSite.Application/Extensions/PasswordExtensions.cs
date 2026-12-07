using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using TaskjooSite.Domain.Shared;

namespace TaskjooSite.Application.Extensions;

public static class PasswordExtensions
{
    private const int SaltSize = 16;
    private const int HashSize = 32; 
    private const int Iterations = 210000; 

    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512;

    public static string HashPassword(this string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

        return $"{Convert.ToHexString(hash)}-{Convert.ToHexString(salt)}";
    }

    public static bool VerifyPassword(this string password, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            return false;

        string[] parts = passwordHash.Split('-');
        if (parts.Length != 2)
            return false; 
        try
        {
            byte[] hash = Convert.FromHexString(parts[0]);
            byte[] salt = Convert.FromHexString(parts[1]);

            byte[] inputHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, hash.Length);

            return CryptographicOperations.FixedTimeEquals(hash, inputHash);
        }
        catch
        {
            return false; 
        }
    }

    public static Result PasswordIsValid(this string password, int minLength = 8, bool requiredUpperCase = true, bool requiredLowerCase = true)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return Result.Failure(ErrorMessages.RequiredError);
        }

        if (password.Length < minLength)
        {
            return Result.Failure(string.Format(ErrorMessages.PasswordMinLengthError, minLength));
        }

        if (requiredUpperCase && !Regex.IsMatch(password, "[A-Z]"))
        {
            return Result.Failure(ErrorMessages.PasswordRequiredUpperCaseError);
        }

        if (requiredLowerCase && !Regex.IsMatch(password, "[a-z]"))
        {
            return Result.Failure(ErrorMessages.PasswordRequiredLowerCaseError);
        }

        return Result.Success();
    }

    #region Legacy Methods (اصلاح‌شده)

    [Obsolete("MD5 منسوخ و ناامن است. از HashPassword استفاده کنید.")]
    public static string EncodePasswordMd5(string password)
    {
        byte[] originalBytes = Encoding.UTF8.GetBytes(password);
        byte[] encodedBytes = MD5.HashData(originalBytes);
        return BitConverter.ToString(encodedBytes);
    }

    [Obsolete("SHA512 بدون Salt ناامن است. از HashPassword استفاده کنید.")]
    public static string EncodePasswordSHA512(this string pass)
    {
        byte[] originalBytes = Encoding.UTF8.GetBytes(pass);
        byte[] encodedBytes = SHA512.HashData(originalBytes);
        return Convert.ToBase64String(encodedBytes);
    }

    #endregion
}