namespace TalkifySite.Application.DTOs.Pasargad;

public class PasargadGetTokenRequestDto
{
    public required string UserName { get; set; }

    public required string Password { get; set; }
}

public class PasargadPurchaseRequestDto
{
    public long Amount { get; set; }

    public required string CallBackApi { get; set; }

    public required string Description { get; set; }

    public required string Invoice { get; set; }

    public required string InvoiceDate { get; set; }

    public string MobileNumber { get; set; } = string.Empty;

    public string PayerMail { get; set; } = string.Empty;

    public string PayerName { get; set; } = string.Empty;

    public int ServiceCode { get; set; }

    public required string ServiceType { get; set; }

    public required string TerminalNumber { get; set; }

    public string NationalCode { get; set; } = string.Empty;

    public string Pans { get; set; } = string.Empty;
}

public class PasargadPaymentInquiryRequestDto
{
    public required string InvoiceId { get; set; }
}

public class PasargadConfirmTransactionRequestDto
{
    public required string Invoice { get; set; }

    public required string UrlId { get; set; }
}
