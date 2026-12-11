using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Wallet;

public class CreateWalletDepositViewModel
{
    [Display(Name = "مبلغ شارژ")]
    [Required(ErrorMessage = "لطفاً مبلغ شارژ را وارد کنید.")]
    [Range(1000, 1000000000, ErrorMessage = "مبلغ شارژ معتبر نیست.")]
    public decimal Amount { get; set; }

    public int? UserId { get; set; }

    
    
    [Display(Name = "درگاه")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public short GatewayId  { get; set; }

    public string? UserIP { get; set; }
    
    public string? UserOS { get; set; }
}

