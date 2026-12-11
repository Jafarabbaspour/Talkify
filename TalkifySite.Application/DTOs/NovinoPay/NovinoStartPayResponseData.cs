using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.NovinoPay;

public record NovinoStartPayResponseData
{
    [JsonProperty("wage")]
    public int Wage { get; set; }

    [JsonProperty("wage_payer")]
    public string WagePayer { get; set; }

    [JsonProperty("authority")]
    public string Authority { get; set; }

    [JsonProperty("trans_id")]
    public long TransId { get; set; }
    
    [JsonProperty("payment_url")]
    public string PaymentUrl { get; set; }
}