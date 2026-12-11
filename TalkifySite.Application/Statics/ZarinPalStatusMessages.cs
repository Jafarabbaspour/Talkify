using TalkifySite.Domain.Enums.Payment;

namespace TalkifySite.Application.Statics;

public static class ZarinPalStatusMessages
{
    public static string? GetMessage(ZarinPalStatusCode? status)
    {
        if (status == null)
            return null;
        
        return status switch
        {
            ZarinPalStatusCode.ValidationError =>
                "خطای اعتبارسنجی.",

            ZarinPalStatusCode.InvalidTerminal =>
                "مرچنت کد یا آدرس IP معتبر نیست.",

            ZarinPalStatusCode.InactiveTerminal =>
                "مرچنت کد فعال نیست. لطفاً با پشتیبانی زرین‌پال تماس بگیرید.",

            ZarinPalStatusCode.TooManyAttempts =>
                "تعداد درخواست‌ها بیش از حد مجاز است. لطفاً بعداً دوباره تلاش کنید.",

            ZarinPalStatusCode.TerminalLimitReached =>
                "محدودیت تراکنش ترمینال به پایان رسیده است.",

            ZarinPalStatusCode.CallbackDomainMismatch =>
                "دامنه Callback با دامنه ثبت‌شده درگاه مطابقت ندارد.",

            ZarinPalStatusCode.SuspendedTerminal =>
                "درگاه پرداخت غیرفعال یا معلق شده است. لطفاً با پشتیبانی زرین‌پال تماس بگیرید.",

            ZarinPalStatusCode.InvalidTerminalUserLevel =>
                "سطح تأیید پذیرنده برای انجام این عملیات کافی نیست.",

            ZarinPalStatusCode.BlueLevelRestriction =>
                "به دلیل محدودیت سطح آبی پذیرنده، امکان انجام این عملیات وجود ندارد.",

            ZarinPalStatusCode.ReferrerDomainMismatch =>
                "دامنه ارجاع‌دهنده با دامنه ثبت‌شده مطابقت ندارد.",

            ZarinPalStatusCode.TerminalTransactionsBanned =>
                "امکان ایجاد تراکنش برای این ترمینال وجود ندارد.",

            ZarinPalStatusCode.FloatingWagesNotAllowed =>
                "پذیرنده مجاز به استفاده از تسویه اشتراکی شناور نیست.",

            ZarinPalStatusCode.DefaultBankAccountRequired =>
                "ابتدا یک حساب بانکی معتبر برای تسویه در پنل خود ثبت کنید.",

            ZarinPalStatusCode.FloatingWagesAmountExceeded =>
                "مبلغ تسهیم از مبلغ کل تراکنش بیشتر است.",

            ZarinPalStatusCode.InvalidFloatingWagesPercentage =>
                "درصدهای واردشده برای تسهیم معتبر نیست.",

            ZarinPalStatusCode.FixedWagesAmountExceeded =>
                "مبلغ تسهیم از مبلغ کل تراکنش بیشتر است.",

            ZarinPalStatusCode.MaximumWagesRecipientsExceeded =>
                "تعداد دریافت‌کنندگان تسهیم از حد مجاز بیشتر است.",

            ZarinPalStatusCode.MinimumFloatingWageAmount =>
                "حداقل مبلغ تسهیم باید ۱۰,۰۰۰ ریال باشد.",

            ZarinPalStatusCode.InactiveWageIban =>
                "یک یا چند شماره شبای واردشده غیرفعال است.",

            ZarinPalStatusCode.WageIbanNotConfigured =>
                "شماره شبا به‌درستی تعریف نشده است. لطفاً بعداً دوباره تلاش کنید.",

            ZarinPalStatusCode.WageError =>
                "در پردازش اطلاعات تسهیم خطایی رخ داده است.",

            ZarinPalStatusCode.InvalidExpireIn =>
                "مقدار expire_in معتبر نیست.",

            ZarinPalStatusCode.MaximumPaymentAmountExceeded =>
                "حداکثر مبلغ پرداخت ۱۰۰ میلیون تومان است.",

            ZarinPalStatusCode.VerifyAmountMismatch =>
                "مبلغ پرداخت‌شده با مبلغ درخواست‌شده مطابقت ندارد.",

            ZarinPalStatusCode.PaymentFailed =>
                "پرداخت ناموفق بود.",

            ZarinPalStatusCode.UnexpectedVerifyError =>
                "خطای غیرمنتظره‌ای رخ داده است. لطفاً با پشتیبانی زرین‌پال تماس بگیرید.",

            ZarinPalStatusCode.MerchantMismatch =>
                "این تراکنش متعلق به مرچنت کد فعلی نیست.",

            ZarinPalStatusCode.InvalidAuthority =>
                "کد Authority معتبر نیست.",

            ZarinPalStatusCode.PaymentRequestNotFound =>
                "تراکنش موردنظر یافت نشد.",

            ZarinPalStatusCode.ReverseNotAllowed =>
                "امکان بازگردانی این تراکنش وجود ندارد.",

            ZarinPalStatusCode.TransactionNotSuccessful =>
                "تراکنش موفق نبوده یا قبلاً بازگردانی شده است.",

            ZarinPalStatusCode.TerminalIpNotConfigured =>
                "آدرس IP درگاه ثبت نشده است.",

            ZarinPalStatusCode.ReverseTimeExpired =>
                "مهلت بازگردانی تراکنش (۳۰ دقیقه) به پایان رسیده است.",

            ZarinPalStatusCode.Success =>
                "عملیات با موفقیت انجام شد.",

            ZarinPalStatusCode.AlreadyVerified =>
                "این تراکنش قبلاً تأیید (Verify) شده است.",

            _ =>
                "خطای ناشناخته."
        };
    }
}