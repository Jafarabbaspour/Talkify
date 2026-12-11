using System.ComponentModel.DataAnnotations;

namespace GemShell.Domain.Enums.SmsProvider;

public enum SmsProviderType
{
    [Display(Name = "کاوه نگار")]
    Kavenegar,

    [Display(Name = "پارس گرین")]
    ParsGreen,

    [Display(Name = "ملی پیامک")]
    MeliPayamak
}