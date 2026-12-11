using TalkifySite.Domain.Enums.Payment;
using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.ZarrinPal;

public class ZarinPalVerifyResponseDataViewModel
{
    #region Properties

    [JsonProperty("code")]
    public ZarinPalStatusCode Code { get; set; }
    
    [JsonProperty("message")]
    public string Message { get; set; }
    
    [JsonProperty("ref_id")]
    public long RefId { get; set; }

    [JsonProperty("card_pan")]
    public string CardPan { get; set; }

    [JsonProperty("card_hash")]
    public string CardHash { get; set; }

    [JsonProperty("fee_type")]
    public string FeeType { get; set; }

    [JsonProperty("fee")]
    public int Fee { get; set; }

    #endregion
}