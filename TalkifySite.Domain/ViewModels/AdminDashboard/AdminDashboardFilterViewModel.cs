using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.ViewModels.AdminDashboard;

public enum DashboardPeriod
{
    [Display(Name = "امروز")] Today,
    [Display(Name = "دیروز")] Yesterday,
    [Display(Name = "۷ روز اخیر")] Last7Days,
    [Display(Name = "۳۰ روز اخیر")] Last30Days,
    [Display(Name = "ماه جاری")] CurrentMonth,
    [Display(Name = "ماه قبل")] PreviousMonth,
    [Display(Name = "بازه دلخواه")] Custom
}

public class AdminDashboardFilterViewModel
{
    public DashboardPeriod Period { get; set; } = DashboardPeriod.Last30Days;

    /// <summary>Persian date (yyyy/MM/dd), used with <see cref="DashboardPeriod.Custom"/></summary>
    public string? From { get; set; }

    public string? To { get; set; }
}
