using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Reportage;

/// <summary>Where on the site a reportage banner is shown. Values are stored: never renumber, only append.</summary>
public enum ReportagePlacement : byte
{
    [Display(Name = "صفحه اصلی - زیر بخش معرفی")] HomeUnderHero = 1,
    [Display(Name = "وبلاگ - بالای لیست")] BlogList = 2,
    [Display(Name = "وبلاگ - پایان مقاله")] BlogDetail = 3,
    [Display(Name = "راهنما - بالای لیست")] HelpList = 4
}
