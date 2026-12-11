using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Common;
using TalkifySite.Domain.Models.User;
using TalkifySite.Domain.Models.Wallet;

public class WalletTransactionAudit : BaseEntity<int>
{
    public int WalletTransactionId { get; set; }
    public int AdminUserId { get; set; }

    public WalletTransactionStatus OldStatus { get; set; }
    public WalletTransactionStatus NewStatus { get; set; }

    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }

    public string Description { get; set; } = null!;

    public string? IP { get; set; }
    public string? UserAgent { get; set; }

    [ForeignKey(nameof(WalletTransactionId))]
    public WalletTransaction WalletTransaction { get; set; } = null!;

    [ForeignKey(nameof(AdminUserId))]
    public User AdminUser { get; set; } = null!;
}