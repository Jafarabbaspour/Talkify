using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Blog;

public class AdminFilterBlogCategoryViewModel:BasePaging<AdminSideBlogCategoryViewModel>
{

    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
    [Display(Name="عنوان "), FilterInput]
    public string? Title { get; set; }

}