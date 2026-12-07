using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Reportage;

namespace TaskjooSite.Domain.ViewModels.Reportage;

public class AdminSideReportageViewModel
{
    public short Id { get; set; }

    [Display(Name = "عنوان ")]
    public string Title { get; set; }

    [Display(Name = "عنوان لینک")]
    public string LinkTitle { get; set; }

    [Display(Name = "تصویر")]
    public string Image { get; set; }

    [Display(Name = "نمایش در بخش")] 
    public ReportageSection ReportageSection { get; set; }

    [Display(Name = "محل قرارگیری")]
    public ReportageLocation ReportageLocation { get; set; }

    public bool IsDeleted { get; set; } 
}