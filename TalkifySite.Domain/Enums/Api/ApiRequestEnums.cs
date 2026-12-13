using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Api;

// stored as numbers: only append new values
public enum ApiPlanType
{
    [Display(Name = "یک ماهه")]
    OneMonth,

    [Display(Name = "یک ساله")]
    OneYear,

    [Display(Name = "مادام‌العمر")]
    Lifetime
}

public enum ApiRequestStatus
{
    [Display(Name = "در انتظار بررسی")]
    Pending,

    [Display(Name = "ارتباط با کاربر برقرار شد")]
    ConnectionWithUserEstablished,

    [Display(Name = "قرارداد امضا شد")]
    ContractSigned
}
