using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.Reportage;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Reportage;

public class AdminSideFilterReportageViewModel:BasePaging<AdminSideReportageViewModel>
{
    [Display(Name = "عنوان"),FilterInput]
    public string? Title { get; set; }

    [Display(Name = "وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }

    [Display(Name = "نمایش در بخش "), FilterInput]
    public FilterReportageSection ReportageSection { get; set; }

    [Display(Name = "محل قرارگیری"), FilterInput]
    public FilterReportageLocation ReportageLocation { get; set; }
}