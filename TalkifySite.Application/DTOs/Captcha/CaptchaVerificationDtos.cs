using Newtonsoft.Json;

namespace TalkifySite.Application.DTOs.Captcha;

public class GoogleCaptchaVerificationResponseDto
{
    [JsonProperty("success")]
    public bool Success { get; set; }

    // score and action exist only in version 3
    [JsonProperty("score")]
    public decimal Score { get; set; }

    [JsonProperty("action")]
    public string? Action { get; set; }
}

public class ArCaptchaVerificationRequestDto
{
    [JsonProperty("challenge_id")]
    public required string ChallengeId { get; set; }

    [JsonProperty("site_key")]
    public required string SiteKey { get; set; }

    [JsonProperty("secret_key")]
    public required string SecretKey { get; set; }
}

public class ArCaptchaVerificationResponseDto
{
    [JsonProperty("success")]
    public bool Success { get; set; }
}
