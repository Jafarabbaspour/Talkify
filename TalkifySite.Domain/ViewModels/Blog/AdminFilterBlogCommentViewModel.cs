using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.ViewModels.Admin.BlogComment;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Admin.AboutUsComment;

public class AdminFilterBlogCommentViewModel:BasePaging<AdminBlogCommentViewModel>
{
    [FilterInput]
    [Display(Name = "نام و نام خانوادگی کاربر")]
    public string? UserName { get; set; }
    [FilterInput]
    [Display(Name = "حذف")]
    public DeleteStatus DeleteStatus { get; set; }
}