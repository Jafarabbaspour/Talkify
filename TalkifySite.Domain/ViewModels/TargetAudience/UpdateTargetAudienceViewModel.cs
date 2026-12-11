using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.License;

public class UpdateTargetAudienceViewModel
{
    public int Id { get; set; }
    [Display(Name="نام مدرک")]
    public string Title { get; set; }
    [Display(Name="تصویر")]
    public string? ImageName { get; set; }    
    
    [Display(Name="تصویر")]
    public IFormFile? ImageFile { get; set; }
    
    [Display(Name="توضیحات")]
    public string? Description { get; set; }    
    
    [Display(Name="توضیحات کوتاه ")]
    public string ShortDescription { get; set; }    
}