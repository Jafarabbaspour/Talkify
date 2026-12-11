using TalkifySite.Domain.Enums.Payment;
using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.ZarrinPal;

public class ResponseZarinPalPaymentDataViewModel
{
    #region Propeties

    [JsonProperty("code")]
    public ZarinPalStatusCode Code { get; set; }
    
    [JsonProperty("message")]
    public string Message { get; set; }
    
    [JsonProperty("authority")]
    public string Authority { get; set; }

    [JsonProperty("fee_type")]
    public string FeeType { get; set; }
    
    [JsonProperty("fee")]
    public int Fee { get; set; }

    #endregion
}