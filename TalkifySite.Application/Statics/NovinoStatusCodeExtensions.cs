using TalkifySite.Domain.Enums.Payment;

namespace TalkifySite.Application.Statics;

public static class NovinoStatusCodeExtensions
{
    public static string GetMessage(this NovinoStatus status)
    {
        return status switch
        {
            NovinoStatus.Success =>
                "عملیات موفقیت‌آمیز بود.",

            NovinoStatus.AlreadyVerified =>
                "عملیات پرداخت موفق بوده و قبلاً تأییدیه تراکنش انجام شده است.",

            NovinoStatus.GeneralError =>
                "بروز خطای عمومی. درخواست بر اساس اعتبارسنجی اولیه رد شده است.",

            NovinoStatus.InvalidMerchant =>
                "کد پذیرنده وارد شده نامعتبر یا غیرفعال است.",

            NovinoStatus.InvalidServerIp =>
                "IP سرور درخواست‌دهنده معتبر نیست.",

            NovinoStatus.InvalidCallbackUrl =>
                "آدرس بازگشتی با آدرس ثبت‌شده در درگاه پرداخت مطابقت ندارد.",

            NovinoStatus.InvalidAmount =>
                "مبلغ ارسال شده صحیح نیست.",

            NovinoStatus.AmountExceededLimit =>
                "مجموع مبلغ تراکنش و کارمزد نباید بیش از ۱٬۰۰۰٬۰۰۰٬۰۰۰ ریال باشد.",

            NovinoStatus.InvalidCardNumber =>
                "شماره کارت ارسالی معتبر نیست.",

            NovinoStatus.InvalidDestinationWebService =>
                "وب‌سرویس مقصد معتبر نیست. لطفاً با پشتیبانی تماس بگیرید.",

            NovinoStatus.TransactionCreationFailed =>
                "بروز خطای سیستمی. ایجاد تراکنش با خطا مواجه شد.",

            NovinoStatus.InvalidAuthority =>
                "مقدار Authority معتبر نیست یا با کد پذیرنده مطابقت ندارد.",

            NovinoStatus.VerifyAmountMismatch =>
                "مبلغ ارسال شده برای تأیید با مبلغ تراکنش یکسان نیست.",

            NovinoStatus.WaitingForPayment =>
                "تراکنش در انتظار پرداخت است.",

            NovinoStatus.UnsuccessfulTransaction =>
                "تراکنش ناموفق بوده و امکان تأیید آن وجود ندارد.",

            NovinoStatus.VerificationExpired =>
                "مهلت تأیید تراکنش به پایان رسیده و مبلغ به حساب پرداخت‌کننده بازخواهد گشت.",

            NovinoStatus.TransactionRefunded =>
                "تراکنش به حساب پرداخت‌کننده مرجوع شده است.",

            NovinoStatus.PaymentSessionExpired =>
                "نشست (Session) پرداخت منقضی شده است.",

            NovinoStatus.BankVerificationFailed =>
                "بروز خطای بانکی. تأیید تراکنش از سمت بانک رد شد.",

            NovinoStatus.CardNumberRequired =>
                "ارسال شماره کارت برای انجام پرداخت الزامی است.",

            _ =>
                "خطای درگاه پرداخت."
        };
    }
    
}