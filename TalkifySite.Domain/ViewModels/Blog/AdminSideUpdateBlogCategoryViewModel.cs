using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Blog;

public class AdminSideUpdateBlogCategoryViewModel
{
    public byte Id { get; set; }

    [Display(Name = "عنوان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(150, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }
    
    [Display(Name="تصویر")]
    public IFormFile? ImageFile { get; set; }
    
    [Display(Name="تصویر")]
    public string? Image { get; set; }
   
    [Display(Name="توضیحات کوتاه ")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(150, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? ShortDescription { get; set; }   
    
}