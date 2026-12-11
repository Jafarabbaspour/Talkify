using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Wallet;

namespace TalkifySite.Domain.ViewModels.Wallet;

public class AdminWalletTransactionViewModel
{
    public int Id { get; set; }

    [Display(Name = "نوع تراکنش")]
    public WalletTransactionType Type { get; set; }

    [Display(Name = "وضعیت")]
    public WalletTransactionStatus Status { get; set; }

    [Display(Name = "مبلغ")]
    public decimal Price { get; set; }

    [Display(Name = "کد پیگیری")]
    public string TrackingCode { get; set; } = null!;

    [Display(Name = "کاربر")]
    public string? UserFullName { get; set; }


    [Display(Name = "تاریخ ثبت")]
    public DateTime CreatedDate { get; set; }
}