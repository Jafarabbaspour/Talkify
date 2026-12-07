using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TaskjooSite.Domain.ViewModels.License;

public class CreateWhyUsViewModel
{
    [Display(Name="عنوان  ")]
    public string Title { get; set; }
    
    [Display(Name="تصویر")]
    public IFormFile Image { get; set; }
    
    [Display(Name="شرح")]
    public string Description { get; set; }    
   
    
   
}