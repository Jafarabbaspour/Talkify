using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.ZarrinPal;

public class RequestZarinPalPaymentMetaDataViewModel
{
    [JsonProperty("mobile")]
    public string? Mobile { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }
}