namespace TalkifySite.Domain.Shared;

public static class SuccessMessages
{
    public const string SuccessfullyDone = "با موفقیت انجام شد !";
    
    public const string UpdateSuccessfullyDone = "ویرایش با موفقیت انجام شد.";

    public const string InsertSuccessfullyDone = "افزودن با موفقیت انجام شد.";

    public const string SavedChangesSuccessfully = "تغییرات با موفقیت اعمال شد";

    public const string DeleteSuccess = "عملیات حذف با موفقیت انجام شد";

    public const string RecoverSuccess = "عملیات بازگردانی با موفقیت انجام شد";
    
    public const string OtpCodeSentSuccessfully = " کد تایید برای شما ارسال شد";
    
    public const string WelcomeSuccessMessage = "خوش آمدید...";
    
    public const string LoginSuccessfullyDone = "ورود به حساب کاربری با موفقیت انجام شد";
    
    public const string OtpSentSuccessfullyDone = "کد تایید برای شما ارسال شد";

    public const string MessageSentSuccessfully = "پیام شما با موفقیت ارسال شد ";

    public const string EmailSentSuccessfully = "ایمیل با موفقیت ارسال شد ";
    
    public const string SmsSentSuccessfully = "پیامک با موفقیت برای شما ارسال شد";
    
    public const string SmsSentToUserSuccessfully = "پیامک با موفقیت ارسال شد";
    
    public const string ChangePasswordSuccess = "رمز عبور با موفقیت تغییر کرد";

    public const string UpdateAvatarSuccessfullyDone = "تصویر پروفایل با موفقیت تغییر کرد";  

    public const string DeleteAvatarSuccessfullyDone = "تصویر پروفایل با موفقیت حذف شد";  


    
}


public static class ErrorMessages
{
    public const string CaptchaKeysRequiredError = "برای استفاده از این کپتچا باید هر دو کلید ثبت و کپتچا فعال باشد.";
    public const string CaptchaInUseError = "این کپتچا در یکی از فرم‌ها استفاده می‌شود. ابتدا نوع کپتچای آن فرم را تغییر دهید.";
    #region Added for payments
    public const string AmountTooLargeForGatewayError = "مبلغ از سقف این درگاه بیشتر است. درگاه دیگری انتخاب کنید.";

    public const string OrderFailedMoneyInWallet = "پرداخت شما موفق بود و مبلغ به کیف پول شما اضافه شد، اما ثبت سفارش انجام نشد. می‌توانید از صفحه پلن‌ها با موجودی کیف پول دوباره خرید کنید.";

    public const string OfficialInvoiceFailedMoneyInWallet = "پرداخت شما موفق بود و مبلغ به کیف پول شما اضافه شد، اما درخواست فاکتور رسمی ثبت نشد.";

    public const string OrderFailedPlaceTakenMoneyInWallet = "پرداخت شما موفق بود و مبلغ به کیف پول شما اضافه شد، اما مهلت نگه‌داشتن جای شما تمام شد و این جا پر شده است. از صفحه خرید پلن، اولین زمان شروع آزاد را رزرو کنید و با موجودی کیف پول پرداخت کنید.";
   
    public const string PaymentCallbackError =
        "در فرآیند بازگشت از درگاه پرداخت خطایی رخ داده است. در صورت کسر وجه از حساب شما، مبلغ پرداختی حداکثر ظرف 72 ساعت آینده به حساب شما بازگردانده خواهد شد.";
    public const string PaymentDiscrepancyOfInformationError =
        "پرداخت شما بدلیل مغایرت در اطلاعات پرداختی با شکست مواجه شد.";
    
    public const string PaymentGatewayNotFound = "درگاه پرداخت پیدا نشد.";
    public const string RealEstateNotFoundError = "دفتر املاک یافت نشد";
    
    public const string RequestPaymentNotFoundError = "درخواست پرداخت شما معتبر نمی باشد.";
    #endregion

    public const string NotValid = "{0} وارد شده معتبر نمی باشد";
    
    public const string UserNotActiveError = "حساب کاربری شما غیرفعال می باشد";

    public const string MobileNotValid = "شماره همراه وارد شده معتبر نمی باشد"; 

    public const string MinRangeError = "{0} باید بزرگتر از {1} باشد";

    public const string MaxRangeError = "{0} باید کوچکتر از {2} باشد";

    public const string RangeError = "{0} باید بین عدد {1} و عدد {2} باشد";

    public const string MinRangeErrorForPrice = "{0} باید بزگتر از {1} ریال باشد";

    public const string RangeErrorForPrice = "{0} باید بین {1} ریال و {2} ریال باشد";

    public const string MaxRangeErrorForPrice = "{0} باید کوچکتر از {2} ریال باشد";

    public const string MaxLengthError = "تعداد کاراکتر مجاز {1} عدد می باشد";

    public const string NullValue = "لطفا فیلدهای فرم را به درستی کامل نمایید";

    public const string NotFoundError = "موردی یافت نشد";

    public const string SlugExistError = "عنوان در url از قبل موجود است";

    public const string SlugsDuplicateError = "در عنوان در url های وارد شده توسط شما عنوان تکراری موجود می باشد";

    public const string TitleExistError = "عنوان از قبل موجود است";

    public const string CannotGrantMoreThanOwnError =
        "فقط مدیر کل می‌تواند مدیر کل را تغییر دهد، و دسترسی‌ای که خودتان ندارید قابل واگذاری نیست.";

    public const string OperationFailedError = "عملیات شکست خورد";

    public const string MinLengthError = "کاراکترهای {0} نمیتواند کمتر از {1} باشد";

    public const string RequiredError = "لطفا {0} را وارد کنید";
    public const string AtLeastOneRequired = "حداقل یک {0} را انتخاب کنید";

    public const string RegexIncorrectFormat = "{0} را با فرمت درست وارد کنید";

    public const string DuplicatedError = "{0} قبلا انتخاب شده است";

    public const string DuplicatedNewsletterEmailError = "شما قبلا در عضو خبرنامه شده اید";

    public const string DuplicatedDeletedError = "{0}  در لیست حذف شده ها تکراری است";

    public const string FileSizeError = "سایز فایل نمیتواند بیشتر از {0} مگابایت باشد";

    public const string PasswordRequiredUpperCaseError = "رمز عبور نیازمند حروف بزرگ می باشد";

    public const string PasswordRequiredLowerCaseError = "رمز عبور نیازمند حروف کوچک می باشد";

    public const string PasswordRequiredError = "لطفا کلمه عبور خود را وارد نمایید";

    public const string PasswordMinLengthError = "کلمه عبور نمی تواند کمتر از {0} کاراکتر باشد";

    public const string BadRequestError = "درخواست شما نامعتر است";

    public const string InvalidConfirmationCode = "کد وارد شده صحیح نمی باشد";

    public const string UserBannedError = "حساب کاربری شما به علت {0} مسدود شده است";

    public const string ExpireConfirmCodeError = "کد وارد شده منقضی شده است";

    public const string NullConfirmCode = "کد تایید را وارد کنید";

    public const string AmountNotValidError = "مبلغ وارد شده صحیح نمی باشد";
    
    public const string NotEnoughBalance = "موجودی کیف پول کافی نمی باشد";

    public const string AlreadyExistError = "{0} از قبل موجود است";

    public const string ReCaptchaValidateError = "کپتچا تایید نشد";

    public const string BannerInUseError = "این بنر قبلا استفاده شده است";

    public const string SelectAvatarError = "لطفا آواتار را انتخاب کنید";

    public const string NotAuthenticatedError = "برای انجام عملیات، ابتدا وارد حساب کاربری خود شوید";

    public const string DuplicateRequest = "شما قبلا درخواست خود را ثبت کرده اید";

    public const string ModelNotValidError = "اطلاعات وارد شده صحیح نمی باشد";

    public const string SomethingWentWrong = "مشکلی پیش آمده است";

    public const string MobileOrPasswordNotValidError = "شماره موبایل یا رمز عبور صحیح نمی باشد";

    public const string TooManyPasswordTriesError = "تعداد تلاش‌ها زیاد است. چند دقیقه دیگر دوباره تلاش کنید یا با کد یکبار مصرف وارد شوید";

    public const string TooManyCodeAttemptsError = "تعداد تلاش‌ها زیاد است. کد جدید بگیرید";
    
    public const string SelectError = "لطفا {0} را انتخاب کنید";

    public const string InvalidShabaNumberError = "شماره شبا وارد شده صحیح نمی باشد";

    public const string UserNotFoundError = "کاربر یافت نشد";

    public const string InvalidInformationError = "اطلاعات وارد شده صحیح نمی باشد";

    public const string EmailSendError = "ارسال ایمیل با شکست مواجه شد";

    public const string MobileNotValidError = "شماره موبایل وارد شده صحیح نمی باشد";
        
    public const string EmailNotValidError = "ایمیل وارد شده صحیح نمی باشد";

    public const string StartDateBiggerThanEndDateError = "تاریخ شروع نمی تواند بزرگ تر از تاریخ پایان باشد";

    public const string DateConvertError = "فرمت تاریخ وارد شده صحیح نمی باشد";
    
    public const string PasswordInvalidError = "کلمه عبور وارد شده صحیح نمی باشد";
   
    public const string AccountNotActiveError = "اکانت شما فعال نمی باشد";
 
    public const string PasswordAndRePasswordNotMatch = "کلمه عبور و تکرار آن مغایرت دارند";
    
    public const string YouAreRegisteredAlreadyIfForgetPasswordUseForgetPassword = "شما قبلاً ثبت‌نام نمونده اید. اگر کلمه عبور خود را فراموش کرده‌اید، آن را بازیابی کنید";
   
    public const string FileFormatError = "فرمت فایل آپلود شده نامعتبر می باشد";
    
    public const string OtpCodeIsNotCorrect = "کد وارد شده صحیح نمی باشد";
    
    public const string WrongRateEnteredPleaseEnterOneDollarPrice = "مبلغ وارد شده اشتباه می باشد. لطفا قیمت امروز دلار را به تومان وارد نمایید";
    
    public const string SelectAtLeastOneAccountItem = "لطفا حداقل یک اکانت را انتخاب نمایید";
    
    public const string ConflictError = "{0} وارد شده تکراری می باشد";
    
    public const string ActiveCodeExpireDateTime = "برای ارسال مجدد کد تایید باید از ارسال قبلی حداقل 120 ثانیه گذشته باشد";
    
    public const string ApplicationDontHaveProducts = "برای اپلیکیشن انتخاب شده محصولی یافت نشد";
    
    public const string SelectingCompanyIsMandatory = "سازنده اپلیکیشن را انتخاب نمایید";
    
    public const string PasswordCompareError = "تکرار رمز عبور با رمز عبور وارد شده مطابقت ندارد";
    
    public const string ConflictActiveUserError = "این شماره موبایل بصورت فعال در لیست کاربران موجود است و امکان {0} وجود ندارد.";
    
    public const string AlreadyAnsweredThisMessage = "به این پیام قبلا پاسخ داده شده است";
    
    public const string TicketIsClosed = "این تیکت بسته شده است";
    
    public const string FileArchiveFormatError = "لطفا فایل با پسوند zip یا rar بارگزاری نمایید.";

    public const string FileNotFound = "فایل یافت نشد";

    public const string PLanItemNotFoundError = "آیتم یافت نشد";
    
    public const string PercentOrAmountMustFill = " مبلغ و یا درصد باید مقداردهی شود";
    
    public const string StartDateCanNotBeLessThanToday= "تاریخ شروع نمی تواند کوچکتر از امروز باشد";
    
    public const string EndDateCanNotBeLessThanToday = "تاریخ اتمام نمی تواند کوچکتر از امروز باشد";
    
    public const string EndDateMustBeGreaterThanOrEqualStartDate = "تاریخ اتمام باید بزرگتر یا برابر با تاریخ شروع باشد";
    
    public const string OnlyDiscountsWithCodeCouldHaveRelationWithUser = "ثبت تخفیفات بدون کد تخفیف, برای کاربر مجاز نمی باشد. ";
    
    #region Sms

    public const string SmsDidNotSendError = "ارسال پیامک با خطا مواجه شد";

    #endregion
    
}