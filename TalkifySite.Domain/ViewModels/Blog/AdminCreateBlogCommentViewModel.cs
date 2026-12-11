using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Admin.AboutUsComment;

public class AdminCreateBlogCommentViewModel
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string Review { get; set; }
    public int  BlogId{ get; set; }
}