using TalkifySite.Domain.Enums.Payment;
using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.NovinoPay;

public record NovinoStartPayResponse
{
    [JsonProperty("status")]
    public NovinoStatus Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
    
    [JsonProperty("data")]
    public NovinoStartPayResponseData Data { get; set; }

    [JsonProperty("errors")]
    public List<object>? Errors { get; set; }
}