using TalkifySite.Domain.Enums.Wallet;

namespace TalkifySite.Domain.ViewModels.Wallet;

public class UserWalletTransactionListViewModel
{
    public int Id { get; set; }
    public string? TrackingCode { get; set; }
    public string? Description { get; set; }
    public string? CreateDate { get; set; }
    public decimal Price { get; set; }
    public WalletTransactionType Type { get; set; }
    public WalletTransactionStatus Status { get; set; }
}