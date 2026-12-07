using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.ViewModels.Admin.BlogComment;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Admin.AboutUsComment;

public class AdminFilterBlogCommentViewModel:BasePaging<AdminBlogCommentViewModel>
{
    [FilterInput]
    [Display(Name = "نام و نام خانوادگی کاربر")]
    public string? UserName { get; set; }
    [FilterInput]
    [Display(Name = "حذف")]
    public DeleteStatus DeleteStatus { get; set; }
}