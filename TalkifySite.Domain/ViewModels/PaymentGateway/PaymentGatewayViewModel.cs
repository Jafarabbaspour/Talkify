using TalkifySite.Domain.Enums.PaymentGateway;

namespace TalkifySite.Domain.ViewModels.PaymentGateway;

public record PaymentGatewayViewModel
{
    public string? MerchantId { get; set; }
    
    public string? TerminalId { get; set; }
    
    public string? AdditionalData { get; set; }
    
    public PaymentGatewayType GatewayType { get; set; }
}