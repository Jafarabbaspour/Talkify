using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.ZarrinPal;

public class ZarinPalPaymentResponseDto
{
    #region Propeties

    [JsonProperty("data")]
    [JsonConverter(typeof(ZarinPalObjectOrArrayConverter<ResponseZarinPalPaymentDataViewModel>))]
    public ResponseZarinPalPaymentDataViewModel? Data { get; set; }

    [JsonProperty("errors")]
    [JsonConverter(typeof(ZarinPalObjectOrArrayConverter<ErrorResponseZarinPalPaymentDataViewModel>))]
    public ErrorResponseZarinPalPaymentDataViewModel? Errors { get; set; }

    #endregion
}