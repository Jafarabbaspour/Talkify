using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TaskjooSite.Domain.ViewModels.License;

public class UpdateWhyUsViewModel
{
    public int Id { get; set; }
    
    [Display(Name="نام مدرک")]
    public string Title { get; set; }
    
    [Display(Name="تصویر")]
    public string? ImageName { get; set; }  
    
    [Display(Name="تصویر")]
    public IFormFile? ImageFile { get; set; }
    
    [Display(Name="شرح")]
    public string Description { get; set; }    

}