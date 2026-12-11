using TalkifySite.Domain.Enums.Wallet;

namespace TalkifySite.Domain.ViewModels.Wallet;

public class WalletTransactionDetailViewModel
{
    public int Id { get; set; }
    public WalletTransactionType Type { get; set; }
    public WalletTransactionStatus Status { get; set; }
    public decimal Price { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public string TrackingCode { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ExpireTime { get; set; }
}