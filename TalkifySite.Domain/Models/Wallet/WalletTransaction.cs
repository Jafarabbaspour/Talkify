using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Wallet;

public class WalletTransaction : BaseEntity<int>
{
    public int WalletId { get; set; }

    public int UserId { get; set; }

    public int? OrderId { get; set; }
    public int? AdminUserId { get; set; }

    public WalletTransactionType Type { get; set; }
    public WalletTransactionStatus Status { get; set; }

    /// <summary>set where the reason matters for reports; Refund: a promotion cancelled before it was shown</summary>
    public WalletTransactionCase? Case { get; set; }

    public decimal Price { get; set; }

    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }

    public string TrackingCode { get; set; } = null!;
    public string? Description { get; set; }

    public DateTime? ExpireTime { get; set; }

    public string? IP { get; set; }

    [ForeignKey(nameof(WalletId))]
    public Wallet Wallet { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public User.User User { get; set; } = null!;


    [ForeignKey(nameof(OrderId))]
    public Order.Order? Order { get; set; }

    [ForeignKey(nameof(AdminUserId))]
    public User.User? AdminUser { get; set; }

    public PaymentRequest.PaymentRequest? PaymentRequest { get; set; }

    public ICollection<WalletTransactionAudit> Audits { get; set; }
        = new List<WalletTransactionAudit>();
}