using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.NovinoPay;

public record NovinoVerifyData
{
    [JsonProperty("trans_id")]
    public long TransactionId { get; init; }

    [JsonProperty("ref_id")]
    public string ReferenceId { get; init; }

    [JsonProperty("authority")]
    public string Authority { get; init; }

    [JsonProperty("card_pan")]
    public string CardPan { get; init; }

    [JsonProperty("amount")]
    public long Amount { get; init; }

    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; init; }

    [JsonProperty("buyer_ip")]
    public string BuyerIp { get; init; }

    [JsonProperty("payment_time")]
    public long PaymentTime { get; init; }
}