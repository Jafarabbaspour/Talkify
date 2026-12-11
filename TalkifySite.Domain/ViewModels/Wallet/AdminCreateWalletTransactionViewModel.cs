using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Wallet;

public class AdminCreateWalletTransactionViewModel
{
    [Display(Name = "کاربر")]
    public int UserId { get; set; }


    [Display(Name = "نوع تراکنش")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public WalletTransactionType Type { get; set; }

    [Display(Name = "مبلغ")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [Range(typeof(decimal), "1", "999999999999")]
    public decimal Price { get; set; }

    [Display(Name = "توضیحات")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(600, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Description { get; set; } = null!;
    
    public int AdminUserId { get; set; }
    public string? IP { get; set; }
}