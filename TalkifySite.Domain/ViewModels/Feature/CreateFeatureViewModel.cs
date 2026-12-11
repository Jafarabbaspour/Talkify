using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.License;

public class CreateFeatureViewModel
{
    [Display(Name="عنوان  ")]
    public string Title { get; set; }
    
    [Display(Name="تصویر")]
    public IFormFile? Image { get; set; }
    
    [Display(Name="شرح")]
    public string Description { get; set; }    
   
    
   
}