namespace TalkifySite.Domain.Shared;

public static class SmsMessages
{
    public const string AccountOtpMessage = "{0}: \n" + "کد احراز هویت شما : {1}";
    
    #region User

    public const string ConfirmationCode = "کد تایید شما جهت ورود به تاکیفای {0}";
    
    public const string ConfirmationCodeForPassword = "تاکیفای\n کد تایید شما جهت تغییر رمز عبور {0} می‌باشد.";

    #endregion
}