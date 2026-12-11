namespace TalkifySite.Domain.Shared;

public static class SmsMessages
{
    public const string AccountOtpMessage = "{0}: \n" + "کد احراز هویت شما : {1}";
    
    #region User

    public const string ConfirmationCode = "کد تایید شما جهت ورود به تاکیفای {0}";
    
    public const string ConfirmationCodeForPassword = "تاکیفای\n کد تایید شما جهت تغییر رمز عبور {0} می‌باشد.";

    #endregion

    #region Payment

    // {0} amount in toman, {1} bank tracking code
    public const string WalletChargeSucceeded = "تاکیفای\nکیف پول شما {0} شارژ شد.\nکد پیگیری بانک: {1}";

    public const string OrderPaymentSucceeded = "تاکیفای\nپرداخت {0} موفق بود و طرح شما فعال شد.\nکد پیگیری بانک: {1}";

    public const string OrderFailedMoneyInWallet = "تاکیفای\nپرداخت {0} موفق بود اما فعال‌سازی طرح انجام نشد. مبلغ در کیف پول شماست.\nکد پیگیری بانک: {1}";

    #endregion
}