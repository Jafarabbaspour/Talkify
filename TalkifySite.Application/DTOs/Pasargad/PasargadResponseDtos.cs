namespace TalkifySite.Application.DTOs.Pasargad;

// ResultCode is nullable so that a body without it is never read as success (0).

public class PasargadGetTokenResponseDto
{
    public string? Token { get; set; }
}

public class PasargadPurchaseResponseDto
{
    public int? ResultCode { get; set; }

    public string? ResultMsg { get; set; }

    public PasargadPurchaseDataDto? Data { get; set; }
}

public class PasargadPurchaseDataDto
{
    public string? UrlId { get; set; }

    public string? Url { get; set; }
}

public class PasargadPaymentInquiryResponseDto
{
    public int? ResultCode { get; set; }

    public string? ResultMsg { get; set; }

    public PasargadPaymentInquiryDataDto? Data { get; set; }
}

public class PasargadPaymentInquiryDataDto
{
    public int Status { get; set; }

    public long Amount { get; set; }

    public string? Invoice { get; set; }
}

public class PasargadConfirmTransactionResponseDto
{
    public int? ResultCode { get; set; }

    public string? ResultMsg { get; set; }

    public PasargadConfirmTransactionDataDto? Data { get; set; }
}

public class PasargadConfirmTransactionDataDto
{
    public string? TrackId { get; set; }

    public string? MaskedCardNumber { get; set; }
}
