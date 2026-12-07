using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Shared;
using Microsoft.AspNetCore.Http;
using TaskjooSite.Domain.Enums.Blog;

namespace TaskjooSite.Domain.ViewModels.Admin.Blog;

public class AdminUpdateBlogViewModel
{
    public int Id { get; set; }

    [Display(Name = "نویسنده")]
    public string? Author { get; set; }
    
    [Display(Name = "عنوان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(300,ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }

    
    [Display(Name = "آدرس صفحه")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(350,ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Slug { get; set; }
    
    [Display(Name = "توضیح کوتاه")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(500,ErrorMessage = ErrorMessages.MaxLengthError)]
    public string ShortDescription { get; set; }
    
    [Display(Name = "متن اصلی")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public string Description { get; set; }
    
    [Display(Name = "تصویر")]
    public IFormFile? Image { get; set; }
    
    [Display(Name = "نوع بلاگ")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public BlogType BlogType { get; set; }

    [Display(Name = "آدرس تصویر")]
    public string? ImageUrl { get; set; }
   
    [Display(Name = "تگ بلاگ")]

    public string? Tags { get; set; }
    
    [Display(Name = "مدت زمان مورد نیاز برای مطالعه(ثانیه)")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public int RequiredTimeToRead { get; set; }
    
    [Display(Name = "ویدئو")]
    public string? VideoName { get; set; }
    
    [Display(Name = "دسته بندی")]
    public byte? CategoryId { get; set; }

}