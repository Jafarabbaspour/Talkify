
using GemShell.Domain.Enums.SmsProvider;
using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.SmsProvider;

public sealed class SmsProvider : BaseEntity<byte>
{
    #region Properties

    public SmsProviderType SmsProviderType { get; set; }   
    
    public string Title { get; set; }
    public  string ApiKey { get; set; }  
    public bool IsDefault { get; set; }
    
    #endregion
}