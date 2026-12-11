using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.Reportage;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Reportage;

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