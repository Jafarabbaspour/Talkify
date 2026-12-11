using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Admin.AboutUs;

public class AdminUpdateAboutViewModel
{
    
    [Display(Name = "عنوان ")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(400,ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }

    [Display(Name = "متن اصلی")]
    public string? Text { get; set; }
    
    [Display(Name = "متن توضیحات فوتر")]
    [MaxLength(1000,ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? TextForFooter { get; set; }
    
    [Display(Name = "ویدئو")]
    public string? VideoName { get; set; }
    
    [Display(Name = "ویدئو")]
    public IFormFile? VideoFile { get; set; }
    
    [Display(Name = "تصویر")]
    public string? ImageName { get; set; }
    
    [Display(Name = "تصویر")]
    public IFormFile? ImageFile { get; set; }
    
}