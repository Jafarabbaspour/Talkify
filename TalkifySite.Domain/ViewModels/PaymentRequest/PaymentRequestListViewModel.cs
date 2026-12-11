using TalkifySite.Domain.Enums.Payment;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class PaymentRequestListViewModel
{
    public Guid Id { get; set; }
    public PaymentRequestType Type { get; set; }
    public decimal Price { get; set; }
    public decimal? WalletPaymentAmount { get; set; }
    public bool IsValidated { get; set; }
    public bool Payed { get; set; }
    public string? CardNumber { get; set; }
    public DateTime CreatedDate { get; set; }
}