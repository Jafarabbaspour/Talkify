using TalkifySite.Domain.Enums.Payment;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class VerifyPaymentViewModel
{
    public required string RefId { get; set; }

    public string? CardPan { get; set; }

    public required decimal Price { get; set; }

    public required Guid PaymentRequestId { get; set; }
    
    public required PaymentRequestType RequestType { get; set; }
}