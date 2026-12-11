using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.ZarrinPal;

public class ZarinPalVerifyResponseDto
{
    #region Propeties

    [JsonProperty("data")]
    [JsonConverter(typeof(ZarinPalObjectOrArrayConverter<ZarinPalVerifyResponseDataViewModel>))]
    public ZarinPalVerifyResponseDataViewModel? Data { get; set; }

    [JsonProperty("errors")]
    [JsonConverter(typeof(ZarinPalObjectOrArrayConverter<ErrorResponseZarinPalVerifyDataViewModel>))]
    public ErrorResponseZarinPalVerifyDataViewModel? Errors { get; set; }

    #endregion
}