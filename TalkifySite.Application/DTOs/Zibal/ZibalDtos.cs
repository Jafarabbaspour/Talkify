using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.Zibal;

// https://help.zibal.ir/ipg/ - amounts are in Rial, result 100 is success

public class ZibalPaymentRequestDto
{
    [JsonProperty("merchant")]
    public required string Merchant { get; set; }

    [JsonProperty("amount")]
    public long Amount { get; set; }

    [JsonProperty("callbackUrl")]
    public required string CallbackUrl { get; set; }

    [JsonProperty("description")]
    public required string Description { get; set; }

    [JsonProperty("orderId")]
    public required string OrderId { get; set; }
}

public class ZibalPaymentResponseDto
{
    [JsonProperty("result")]
    public int? Result { get; set; }

    [JsonProperty("trackId")]
    public long? TrackId { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
}

public class ZibalVerifyRequestDto
{
    [JsonProperty("merchant")]
    public required string Merchant { get; set; }

    [JsonProperty("trackId")]
    public long TrackId { get; set; }
}

// no "status" field: it is a number on success but a boolean in some error bodies
public class ZibalVerifyResponseDto
{
    [JsonProperty("result")]
    public int? Result { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("orderId")]
    public string? OrderId { get; set; }

    [JsonProperty("refNumber")]
    public string? RefNumber { get; set; }

    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
}
