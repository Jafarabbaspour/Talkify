using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.SiteAlerts;

/// <summary>Bootstrap colour of an alert. The lower-cased name is the css suffix: Danger gives text-danger.</summary>
public enum SiteAlertType : byte
{
    [Display(Name = "خطر (danger)")]
    Danger = 1,

    [Display(Name = "اطلاعات (info)")]
    Info = 2,

    [Display(Name = "موفقیت (success)")]
    Success = 3,

    [Display(Name = "هشدار (warning)")]
    Warning = 4
}
