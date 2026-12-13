using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.PaymentGateway;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class ClientPaymentRequestViewModel
{
    public Guid Id { get; set; }
    
    public int? UserId { get; set; }

    public int? OrderId { get; set; }

    public int WalletId { get; set; }

    public short? GatewayId { get; set; }
    public decimal Price { get; set; }

    public PaymentRequestType Type { get; set; }
    
    public PaymentGatewayType GatewayType { get; set; }
    
    public string? CardNumber { get; set; }

    public string? RefId { get; set; }
    
    public bool IsValidated { get; set; }

    public bool IsProcessed { get; set; }

    public string CallbackUrl { get; set; } = string.Empty;
}