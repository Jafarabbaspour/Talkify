using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Reportage;
using TalkifySite.Domain.Shared;


namespace TalkifySite.Domain.ViewModels.Reportage;

public class AdminSideUpdateReportageViewModel
{
    public short Id { get; set; }

    [Display(Name = "عنوان ")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(350, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }

    [Display(Name = "شرح")]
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
    public IFormFile? Image { get; set; }

    public string ImageName { get; set; }

    [Display(Name = "محل نمایش بنر")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [EnumDataType(typeof(ReportagePlacement), ErrorMessage = ErrorMessages.RequiredError)]
    public ReportagePlacement? Placement { get; set; }

    [Display(Name = "تاریخ شروع")]
    public string? FromDate { get; set; }

    [Display(Name = "تاریخ پایان")]
    public string? ToDate { get; set; }
}