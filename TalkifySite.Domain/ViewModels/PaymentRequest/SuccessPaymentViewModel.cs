namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class SuccessPaymentViewModel
{
    public string? CardPan { get; set; }

    public  string? GatewayRefId { get; set; }

    public  string? PaymentRefId  { get; set; }

    public string Price { get; set; }   
}