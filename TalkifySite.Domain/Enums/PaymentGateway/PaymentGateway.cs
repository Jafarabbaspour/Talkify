using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.PaymentGateway;

public enum PaymentGatewayType : byte
{
    [Display(Name = "بانک ملی ایران")]
    MeliBank,

    [Display(Name = "زرین پال")]
    Zarinpal,

    [Display(Name = "نوینو")]
    Novino,

    [Display(Name = "سامان کیش")]
    SamanKish,

    [Display(Name = "بانک پاسارگاد")]
    PasargadBank,

    [Display(Name = "اسنپ پی")]
    SnappPay,
    [Display(Name = "دیجی پی")]
    DigiPay,

    // new values go at the end: the number is stored in the database
    [Display(Name = "زیبال")]
    Zibal
}

public enum GatewayStatus
{
    [Display(Name = "پیش فرض")]
    Default,
    [Display(Name = "سایر")]
    Other,
    [Display(Name = "پشتیبان")]
    Backup
}