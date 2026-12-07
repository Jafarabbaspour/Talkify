using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TaskjooSite.Domain.ViewModels.License;

public class CreateTargetAudienceViewModel
{
    [Display(Name="عنوان  ")]
    public string Title { get; set; }
    
    [Display(Name="تصویر")]
    
    public IFormFile Image { get; set; }
    [Display(Name="توضیحات")]
    public string? Description { get; set; }    
    [Display(Name="توضیحات کوتاه ")]
    public string? ShortDescription { get; set; }    
   
    
   
}