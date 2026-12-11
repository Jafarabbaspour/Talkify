using TalkifySite.Domain.Enums.Payment;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class AdminPaymentRequestDetailViewModel
{
    public Guid Id { get; set; }

    public string TrackingCode { get; set; } = null!;

    public string? UserFullName { get; set; }

    public string GatewayTitle { get; set; } = null!;

    public PaymentRequestType Type { get; set; }

    public decimal Price { get; set; }
    public decimal? WalletPaymentAmount { get; set; }

    public bool IsValidated { get; set; }
    public bool Payed { get; set; }

    public string? CardNumber { get; set; }
    public string? PaymentToken { get; set; }

    public string? GatewayRequestPaymentResult { get; set; }
    public string? GatewayCallbackResult { get; set; }
    public string? GatewayVerifyResult { get; set; }

    public int? OrderId { get; set; }
    public int WalletTransactionId { get; set; }

    public DateTime CreatedDate { get; set; }
}