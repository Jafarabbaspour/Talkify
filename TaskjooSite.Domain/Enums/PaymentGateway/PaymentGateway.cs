using System.ComponentModel.DataAnnotations;

namespace TaskjooSite.Domain.Enums.PaymentGateway;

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
    DigiPay
}

public enum GatewayStatus
{
    [Display(Name = "پیش فرض")]
    Default,
    [Display(Name = "سایر")]
    Other
}