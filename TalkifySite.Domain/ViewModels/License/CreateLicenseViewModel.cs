using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.License;

public class CreateLicenseViewModel
{
    [Display(Name="عنوان مدرک ")]
    public string Title { get; set; }
    [Display(Name="تصویر")]
    public IFormFile Image { get; set; }
    [Display(Name="لینک مرتبط")]
    public string? Url { get; set; }    
   
    
   
}