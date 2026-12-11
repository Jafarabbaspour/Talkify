using TalkifySite.Domain.Enums.Payment;
using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.NovinoPay;

public record NovinoVerifyResponse
{
    [JsonProperty("status")]
    public NovinoStatus Status { get; init; }

    [JsonProperty("message")]
    public string? Message { get; init; }

    [JsonProperty("data")]
    public NovinoVerifyData Data { get; init; }

    [JsonProperty("errors")]
    public List<object>? Errors { get; init; }
}