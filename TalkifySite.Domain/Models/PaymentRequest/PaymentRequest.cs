using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Models.Common;
using TalkifySite.Domain.Models.Wallet;

namespace TalkifySite.Domain.Models.PaymentRequest;

public class PaymentRequest : BaseEntity<Guid>
{
    public int UserId { get; set; }

    public int? OrderId { get; set; }
    public int WalletId { get; set; }

    public short?  GatewayId { get; set; }
    public string? RefId { get; set; }
    public decimal? WalletPaymentAmount { get; set; }
    public decimal Price { get; set; }

    public int WalletTransactionId { get; set; }

    public string? GatewayRequestPaymentResult { get; set; }
    public string? GatewayCallbackResult { get; set; }
    public string? GatewayVerifyResult { get; set; }

    public bool IsValidated { get; set; }
    public bool Payed { get; set; }
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
    public string? CardNumber { get; set; }
    public string? PaymentToken { get; set; }
    public string? AdditionalData { get; set; }
    public PaymentRequestType Type { get; set; }
    public decimal OrderTotalAmount { get; set; }
    

    [ForeignKey(nameof(UserId))]
    public User.User User { get; set; } = null!;


    [ForeignKey(nameof(OrderId))]
    public Order.Order? Order { get; set; }

    [ForeignKey(nameof(WalletId))]
    public Wallet.Wallet Wallet { get; set; } = null!;

    [ForeignKey(nameof(GatewayId))]
    public PaymentGateway.PaymentGateway Gateway { get; set; } = null!;

    [ForeignKey(nameof(WalletTransactionId))]
    public WalletTransaction WalletTransaction { get; set; } = null!;
}