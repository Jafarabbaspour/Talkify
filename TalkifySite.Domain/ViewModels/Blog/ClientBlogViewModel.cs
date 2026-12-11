using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Blog;
using TalkifySite.Domain.Models.Blog;

namespace TalkifySite.Domain.ViewModels.Client.Blog;

public class ClientBlogViewModel
{
    public int Id { get; set; }
    
    [Display(Name = "نویسنده")]
    public string? Author { get; set; }
    
    [Display(Name = "عنوان")]
    public string Title { get; set; }
    
    [Display(Name = "آدرس صفحه")]
    public string Slug { get; set; }
    
    [Display(Name = "توضیح کوتاه")]
    public string ShortDescription { get; set; }
    
    [Display(Name = "تصویر")]
    public string? Image { get; set; }
    
    [Display(Name = "مدت زمان مورد نیاز برای مطالعه بر حسب ثانیه")]
    public int TimeToRead { get; set; }
    
    [Display(Name = "ویدئو")]
    public string? Video { get; set; }
    
    [Display(Name = "نوع بلاگ")]
    public BlogType BlogType { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public byte? CategoryId { get; set; }
    public BlogCategory? Category { get; set; }
    public bool ShowBlogInSoftwareFeaturesSectionInMainPage { get; set; }
    public bool ShowBlogInHelpDeskSectionInMainPage { get; set; }
    

}