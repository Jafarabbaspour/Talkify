using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Order;

/// <summary>A paid request for the official invoice of one order; CreatedDate is when it was paid.</summary>
public class OfficialInvoice : BaseEntity
{
    public int UserId { get; set; }
    public int OrderId { get; set; }

    public decimal TaxPercent { get; set; }
    /// <summary>VAT paid for this request; 0 when the order was already taxed at checkout.</summary>
    public decimal Amount { get; set; }
    /// <summary>The wallet withdrawal of Amount. Not linked to the order: the order's withdrawals must sum to its price.</summary>
    public int? WalletTransactionId { get; set; }

    /// <summary>Running invoice number, given when the invoice is made: 1, 2, 3, ...</summary>
    public int? Number { get; set; }
    public byte[]? Pdf { get; set; }
    public DateTime? GeneratedDate { get; set; }
    /// <summary>Set by the first download; the buyer gets one.</summary>
    public DateTime? DownloadedDate { get; set; }

    [ForeignKey(nameof(UserId))]
    public User.User User { get; set; } = null!;

    [ForeignKey(nameof(OrderId))]
    public Order Order { get; set; } = null!;

    [ForeignKey(nameof(WalletTransactionId))]
    public Wallet.WalletTransaction? WalletTransaction { get; set; }
}
