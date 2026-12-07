using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Blog;

public class AdminFilterBlogCategoryViewModel:BasePaging<AdminSideBlogCategoryViewModel>
{

    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
    [Display(Name="عنوان "), FilterInput]
    public string? Title { get; set; }

}