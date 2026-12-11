
using GemShell.Domain.Enums.SmsProvider;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.SmsProvider;

public sealed class SmsProvider : BaseEntity<byte>
{
    #region Properties

    public SmsProviderType SmsProviderType { get; set; }   
    
    public string Title { get; set; }
    public  string ApiKey { get; set; }  

    /// <summary>Melipayamak only: the panel user name.</summary>
    public string? UserName { get; set; }

    /// <summary>The line the message is sent from. Kavenegar uses the account's default line when empty.</summary>
    public string? SenderNumber { get; set; }

    /// <summary>Approved template for one-time codes: Kavenegar template name, Melipayamak bodyId. Empty: plain SMS.</summary>
    public string? OtpTemplate { get; set; }

    public bool IsDefault { get; set; }
    
    #endregion
}