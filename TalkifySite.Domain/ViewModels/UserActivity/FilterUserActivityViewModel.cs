using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.UserActivity;

public class FilterUserActivityViewModel : BasePaging<UserActivityViewModel>
{
    [Display(Name = "توضیحات"), FilterInput]
    public string? Description { get; set; }

    [Display(Name = "آدرس"), FilterInput]
    public string? Url { get; set; }

    [Display(Name = "آی‌پی کاربر"), FilterInput]
    public string? IpAddress { get; set; }

    [Display(Name = "نام مرورگر"), FilterInput]
    public string? BrowserName { get; set; }

    [Display(Name = "موبایل کاربر"), FilterInput]
    public string? Mobile { get; set; }

    [Display(Name = "از تاریخ"), FilterInput]
    public string? FromDate { get; set; }

    [Display(Name = "تا تاریخ"), FilterInput]
    public string? ToDate { get; set; }
}
