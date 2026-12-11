using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Wallet;

public class Wallet : BaseEntity<int>
{
    public int UserId { get; set; }
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
    public decimal Balance { get; set; }

    [ForeignKey(nameof(UserId))]
    public User.User User { get; set; } = null!;


    public ICollection<WalletTransaction> Transactions { get; set; }
        = new List<WalletTransaction>();
}