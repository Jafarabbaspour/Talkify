using TalkifySite.Domain.Enums.Payment;
using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.ZarrinPal;

public class ErrorResponseZarinPalPaymentDataViewModel
{
    #region Propeties

    [JsonProperty("code")]
    public ZarinPalStatusCode Code { get; set; }
    
    [JsonProperty("message")]
    public string Message { get; set; }

    #endregion
}