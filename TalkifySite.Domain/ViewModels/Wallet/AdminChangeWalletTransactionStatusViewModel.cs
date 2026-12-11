using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Wallet;

public class AdminChangeWalletTransactionStatusViewModel
{
    [Required]
    public int WalletTransactionId { get; set; }

    [Display(Name = "وضعیت جدید")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public WalletTransactionStatus Status { get; set; }

    [Display(Name = "توضیحات")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(600, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Description { get; set; } = null!;
    
    public int AdminUserId { get; set; }
    public string? IP { get; set; }
    public string? UserAgent { get; set; }
}