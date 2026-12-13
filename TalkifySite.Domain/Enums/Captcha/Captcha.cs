using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Captcha;

// stored as numbers: only append new values
public enum CaptchaType
{
    [Display(Name = "گوگل کپتچا ورژن دو")]
    GoogleRecaptchaV2,

    [Display(Name = "گوگل کپتچا ورژن سه")]
    GoogleRecaptchaV3,

    [Display(Name = "کپتچای عکسی")]
    ImageCaptcha,

    [Display(Name = "کپتچای عددی")]
    MathCaptcha,

    [Display(Name = "آر کپتچا")]
    ARCaptcha,

    [Display(Name = "بدون کپتچا (بررسی نشود)")]
    None
}

// stored as numbers: only append new values
public enum CaptchaSection
{
    [Display(Name = "فرم ورود")]
    Login,

    [Display(Name = "فرم ثبت‌نام")]
    Register,

    [Display(Name = "فرم تیکت")]
    Ticket,

    [Display(Name = "فرم تماس با ما")]
    ContactUs,

    [Display(Name = "ثبت‌نام وبینار")]
    Webinar,

    [Display(Name = "درخواست همکاری")]
    JobApplication,

    [Display(Name = "درخواست وب‌سرویس (API)")]
    ApiRequest
}
