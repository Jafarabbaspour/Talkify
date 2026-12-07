using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TaskjooSite.Domain.Enums.Reportage;
using TaskjooSite.Domain.Shared;


namespace TaskjooSite.Domain.ViewModels.Reportage;

public class AdminSideCreateReportageViewModel
{
    [Display(Name = "عنوان ")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(350,ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }

    [Display(Name = "توضیحات")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(750, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Description { get; set; }

    [Display(Name = "آدرس لینک")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(350, ErrorMessage = ErrorMessages.MaxLengthError)]
    [Url(ErrorMessage = ErrorMessages.RegexIncorrectFormat)]
    public string LinkAddress { get; set; }

    [Display(Name = "عنوان لینک")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(350, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string LinkTitle { get; set; }

    [Display(Name = "تصویر")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public IFormFile Image { get; set; }

    [Display(Name = "نمایش در بخش ")]
    public ReportageSection ReportageSection { get; set; }

    [Display(Name = "محل قرارگیری")]
    public ReportageLocation ReportageLocation { get; set; }

    [Display(Name = "تاریخ شروع")]
    public string? FromDate { get; set; }

    [Display(Name = "تاریخ پایان")]
    public string? ToDate { get; set; }
}