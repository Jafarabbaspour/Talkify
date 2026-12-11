using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Admin.AboutUsComment;

public class AdminUpdateBlogCommentViewModel
{
    public short Id { get; set; }

    [Display(Name = "متن کامنت")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(500, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Review { get; set; }
}   