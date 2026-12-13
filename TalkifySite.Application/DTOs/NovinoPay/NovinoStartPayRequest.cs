using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.NovinoPay;

public record NovinoStartPayRequest
{
    [JsonProperty("merchant_id")]
    public required string MerchantId { get; set; }

    [JsonProperty("amount")]
    public long Amount { get; set; }

    [JsonProperty("callback_url")]
    public string CallbackUrl { get; set; }
}