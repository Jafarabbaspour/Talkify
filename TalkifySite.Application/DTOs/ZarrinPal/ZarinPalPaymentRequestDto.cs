using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.ZarrinPal;

public class ZarinPalPaymentRequestDto
{
    [JsonProperty("merchant_id")]
    public string MerchantId { get; set; }

    [JsonProperty("amount")]
    public long Amount { get; set; }
    
    [JsonProperty("currency")]
    public string? Currency { get; set; }


    [JsonProperty("description")]
    public string Description { get; set; }

    [JsonProperty("callback_url")]
    public string CallBackUrl { get; set; }

    [JsonProperty("metadata")] 
    public IEnumerable<RequestZarinPalPaymentMetaDataViewModel> MetaData { get; set; } = [];
}