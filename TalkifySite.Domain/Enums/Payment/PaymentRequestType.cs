using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Payment;

public enum PaymentRequestType
{
    [Display(Name = "شارژ کیف پول")]
    Wallet , 
    [Display(Name = "خرید پلن")]
    Order,

    [Display(Name = "فاکتور رسمی")]
    OfficialInvoice
}