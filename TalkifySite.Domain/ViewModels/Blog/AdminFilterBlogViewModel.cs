using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Blog;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Admin.Blog;

public class AdminFilterBlogViewModel : BasePaging<AdminBlogViewModel>
{
    [Display(Name="عنوان "),FilterInput]
    public string? Title { get; set; }
    
    [Display(Name="نویسنده"), FilterInput]
    public string? Author { get; set; }
    
    [Display(Name= "از تاریخ") , FilterInput]
    public string? FromDate { get; set; }
    
    [Display(Name= "تا تاریخ") , FilterInput]
    public string? ToDate { get; set; }

    [Display(Name = "مرتب سازی بر اساس"), FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }

    [Display(Name = "نوع بلاگ")]
     public FilterBlogType BlogType { get; set; }
    
    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
}