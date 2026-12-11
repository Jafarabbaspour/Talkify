using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Wallet;

public class ClientFilterWalletTransactionsViewModel : BasePaging<WalletTransactionListViewModel>
{
    /// <summary>Set by the controller from the signed-in user, never from the form.</summary>
    public int UserId { get; set; }

    [Display(Name = "نوع تراکنش"), FilterInput]
    public WalletTransactionType? Type { get; set; }

    [Display(Name = "وضعیت تراکنش"), FilterInput]
    public WalletTransactionStatus? Status { get; set; }

    [Display(Name = "کد پیگیری"), FilterInput]
    public string? TrackingCode { get; set; }

    [Display(Name = "حداقل مبلغ"), FilterInput]
    public decimal? PriceFrom { get; set; }

    [Display(Name = "حداکثر مبلغ"), FilterInput]
    public decimal? PriceTo { get; set; }

    [Display(Name = "از تاریخ"), FilterInput]
    public string? FromDate { get; set; }

    [Display(Name = "تا تاریخ"), FilterInput]
    public string? ToDate { get; set; }
}