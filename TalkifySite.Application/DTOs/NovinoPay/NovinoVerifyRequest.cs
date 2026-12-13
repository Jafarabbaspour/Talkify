using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.NovinoPay;

public record NovinoVerifyRequest
{
    [JsonProperty("merchant_id")]
    public string MerchantId { get; set; }
    
    [JsonProperty("amount")]
    public long Amount { get; set; }

    [JsonProperty("authority")]
    public string Authority { get; set; }
}