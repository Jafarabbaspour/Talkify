using TalkifySite.Domain.Enums.Payment;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class PaymentRequestDetailViewModel
{
    public Guid Id { get; set; }
    public PaymentRequestType Type { get; set; }
    public decimal Price { get; set; }
    public decimal? WalletPaymentAmount { get; set; }
    public bool IsValidated { get; set; }
    public bool Payed { get; set; }
    public string? CardNumber { get; set; }
    public string? GatewayRequestPaymentResult { get; set; }
    public string? GatewayCallbackResult { get; set; }
    public string? GatewayVerifyResult { get; set; }
    public DateTime CreatedDate { get; set; }
}