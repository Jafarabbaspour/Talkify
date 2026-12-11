using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.ViewModels.Client.Blog;

public class LatestBlogViewModel
{
    public int Id { get; set; }
    
    
    [Display(Name = "عنوان")]
    public string Title { get; set; }
    
    [Display(Name = "آدرس صفحه")]
    public string Slug { get; set; }
    
    [Display(Name = "توضیح کوتاه")]
    public string ShortDescription { get; set; }
    
    [Display(Name = "تصویر")]
    public string? Image { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public int? CategoryId { get; set; }

}