using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Blog;

public enum BlogType
{
    [Display(Name = "مقاله")]
    Article,
    [Display(Name = "فایل راهنمای کاربر")]
    UserGuide
   
}

public enum FilterBlogType
{
    [Display(Name = "همه")]
    All,
    [Display(Name = "مقاله")]
    Article,
    [Display(Name = "فایل راهنمای کاربر")]
    UserGuide
   
}