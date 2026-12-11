using System.Security.Cryptography;
using System.Text;

namespace TalkifySite.Application.Extensions;

/// <summary>
/// A fingerprint of what a sign-in was based on. A new password or mobile number changes it,
/// which ends every older session of the account.
/// </summary>
public static class SessionStamp
{
    public static string Of(int userId, string mobile, string? passwordHash) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes($"{userId}|{mobile}|{passwordHash}")));
}
