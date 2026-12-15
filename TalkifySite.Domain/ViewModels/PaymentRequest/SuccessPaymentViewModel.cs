namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class SuccessPaymentViewModel
{
    public string? CardPan { get; set; }

    public  string? GatewayRefId { get; set; }

    public  string? PaymentRefId  { get; set; }

    public string Price { get; set; }

    /// <summary>What was paid for; the page offers the matching next step.</summary>
    public Enums.Payment.PaymentRequestType? Type { get; set; }   
}