namespace TalkifySite.Application.DTOs.Melli;

public class MelliPaymentRequestDto
{
    public required string TerminalId { get; set; }

    public required string MerchantId { get; set; }

    public long Amount { get; set; }

    public required string SignData { get; set; }

    public required string ReturnUrl { get; set; }

    public DateTime LocalDateTime { get; set; }

    public long OrderId { get; set; }
}

public class MelliPaymentResponseDto
{
    public string? ResCode { get; set; }

    public string? Token { get; set; }

    public string? Description { get; set; }
}

public class MelliVerifyRequestDto
{
    public required string Token { get; set; }

    public required string SignData { get; set; }
}

public class MelliVerifyResponseDto
{
    public string? ResCode { get; set; }

    public string? Description { get; set; }

    public long Amount { get; set; }

    /// <summary>Bank reference number (the spelling is Sadad's).</summary>
    public string? RetrivalRefNo { get; set; }

    public string? OrderId { get; set; }
}
