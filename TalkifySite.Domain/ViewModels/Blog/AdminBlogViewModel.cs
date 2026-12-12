using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Enums.Blog;

namespace TalkifySite.Domain.ViewModels.Admin.Blog;

public class AdminBlogViewModel
{
    [Display(Name = "شناسه")] 
    public int Id { get; set; }
    [Display(Name = "عنوان")]
    public string Title { get; set; }
    [Display(Name = "زمان موردنیاز برای مطالعه")]
    public int RequiredTimeToRead { get; set; }
    public bool IsDeleted { get; set; }
    [Display(Name = "نویسنده")]
    public string? Author { get; set; }
    public string? Image { get; set; }
    public DateTime CreatedDate { get; set; }
    
    [Display(Name = "نوع بلاگ")]
    public BlogType BlogType { get; set; }
    public string? CategoryName { get; set; }
    public bool ShowBlogInSoftwareFeaturesSectionInMainPage { get; set; }
    public bool ShowBlogInHelpDeskSectionInMainPage { get; set; }
    public int UsefulYes { get; set; }
    public int UsefulNo { get; set; }

}