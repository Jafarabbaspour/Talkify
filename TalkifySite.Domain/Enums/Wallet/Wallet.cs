using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Wallet;

public enum WalletTransactionCase:byte
{
    [Display(Name = "تخفیف")]
    Discount,
    
    [Display(Name = "شارژ کیف پول")]
    ChargeWallet,
    
    [Display(Name = "عودت وجه")]
    Refund,
    
    [Display(Name = "برداشت از کیف پول")]
    DischargeWallet ,
    
    [Display(Name = "موارد دیگر")]
    OtherCase ,

    [Display(Name = "فاکتور رسمی")]
    OfficialInvoice
}

public enum TransactionWay:byte
{
    [Display(Name = "آنلاین")] 
    Online,
    
    
    [Display(Name = "چک")] 
    Check,
    
    [Display(Name = "واریز به حساب")] 
    DepositToAccount,
    
    [Display(Name = "کارت به کارت")] 
    CardToCard,
   
    [Display(Name = "تخفیف")]
    Discount
}

public enum FilterWalletTransactionType:byte
{
    [Display(Name = "همه")]
    All,
    
    [Display(Name = "واریز")]
    Debtor,
    
    [Display(Name = "برداشت")]
    Creditor
}

public enum FilterWalletTransactionStatus : byte
{
    [Display(Name = "همه")]
    All,
    
    [Display(Name = "پرداخت شده")]
    Payed,
    
    [Display(Name = "پرداخت نشده")]
    NotPayed,
}

public enum FilterWalletTransactionCase:byte
{
    [Display(Name = "همه")]
    All,
    
    [Display(Name = "تخفیف")]
    Discount,
    
    [Display(Name = "شارژ کیف پول")]
    ChargeWallet,
    
    [Display(Name = "عودت وجه")]
    Refund,
    
    [Display(Name = "موارد دیگر")]
    OtherCase
}

public enum FilterWalletTransactionWay:byte
{
    [Display(Name = "همه")]
    All,
    
    [Display(Name = "آنلاین")] 
    Online,
    
    [Display(Name = "واریز به حساب")] 
    DepositToAccount,
    
    [Display(Name = "کارت به کارت")] 
    CardToCard,
    
    [Display(Name = "دستگاه پز")] 
    POS,
   
    [Display(Name = "تخفیف")]
    Discount
}


public enum WalletSortBy
{
    [Display(Name = "صعودی")]
    Ascending ,
    [Display(Name = "نزولی")]
    Descending ,
}

public enum WalletTransactionType : byte
{
    Deposit = 1,
    Withdrawal = 2
}

public enum WalletTransactionStatus : byte
{
    Pending = 1,
    Successful = 2,
    Failed = 3
}

public enum DiscountType : byte
{
    None = 0,
    PlanDiscount = 1,
    DiscountCode = 2,
    AdminDiscount = 3,
    // only the ads-count discount was applied to the order
    CountDiscount = 4
}