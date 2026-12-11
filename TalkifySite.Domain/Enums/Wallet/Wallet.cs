using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Wallet;

public enum TransactionType:byte
{
    [Display(Name = "واریز")]
    Debtor,
    
    [Display(Name = "برداشت")]
    Creditor
}

public enum TransactionCase:byte
{
    [Display(Name = "تخفیف")]
    Discount,
    
    [Display(Name = "خرید پلن")]
    BuyCourse,
    
    [Display(Name = "شارژ کیف پول")]
    ChargeWallet,
    
    [Display(Name = "تسویه حساب")]
    Checkout,
}

public enum TransactionWay:byte
{
    [Display(Name = "آنلاین")] 
    Online,
    
    [Display(Name = "نقدی")] 
    Cash,
    
    [Display(Name = "چک")] 
    Check,
    
    [Display(Name = "واریز به حساب")] 
    DepositToAccount,
    
    [Display(Name = "کارت به کارت")] 
    CardToCard,
    
    [Display(Name = "دستگاه پز")] 
    POS,
   
    [Display(Name = "تخفیف")]
    Discount
}