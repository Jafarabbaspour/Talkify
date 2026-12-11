using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.ViewModels.Client.Blog;

public class MainPageSoftwareFeatureBlogViewModel
{
    public int Id { get; set; }
    
    [Display(Name = "عنوان")]
    public string Title { get; set; }
    
    [Display(Name = "آدرس صفحه")]
    public string Slug { get; set; }
    
    [Display(Name = "توضیح کوتاه")]
    public string ShortDescription { get; set; }
    
    public DateTime CreatedDate { get; set; }
    
    public int? CategoryId { get; set; }

}

public class MainPageSoftwareFeaturesBlogViewModel
{
    public MainPageSoftwareFeatureBlogViewModel FirstBlog { get; set; }
    public MainPageSoftwareFeatureBlogViewModel SecondBlog { get; set; }
    public MainPageSoftwareFeatureBlogViewModel ThirdBlog { get; set; }
    public MainPageSoftwareFeatureBlogViewModel FourthBlog { get; set; }
    public MainPageSoftwareFeatureBlogViewModel FifthBlog { get; set; }
    public MainPageSoftwareFeatureBlogViewModel SixthBlog { get; set; }
}