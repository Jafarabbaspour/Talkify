using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.ElectronicSymbol;

public class AdminSideUpdateElectronicSymbolViewModel
{
    public short Id { get; set; }

    [Display(Name = "عنوان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(300, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }


    [Display(Name = "آدرس نماد")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(300, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Url { get; set; }
    
    [Display(Name = "تصویر")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public IFormFile? Image { get; set; }

    public string ImageName { get; set; }

    [Display(Name = "اولویت (اولویت عدد صفر بالاتر است)")]
    [Range(0, 1000, ErrorMessage = ErrorMessages.RangeError)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public short Order { get; set; }
}