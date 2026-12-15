using TalkifySite.Domain.Enums.PaymentGateway;

namespace TalkifySite.Domain.ViewModels.PaymentGateway;

public class AdminSidePaymentGatewayViewModel
{
    public short Id { get; set; }

    public string Title { get; set; }

    public string Image { get; set; }

    public PaymentGatewayType GatewayType { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }
}