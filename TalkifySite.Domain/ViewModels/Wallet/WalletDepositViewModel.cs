using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Wallet;

public class WalletDepositViewModel
{
    [Display(Name = "مبلغ")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [Range(typeof(decimal), "1", "999999999999",
        ErrorMessage = "مبلغ وارد شده معتبر نیست.")]
    public decimal Price { get; set; }

    [Display(Name = "درگاه پرداخت")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public short GatewayId { get; set; }
}