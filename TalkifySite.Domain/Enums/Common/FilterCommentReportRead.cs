using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Common;

public enum FilterCommentReportRead
{
    [Display(Name = "همه")]
    All ,
    [Display(Name = "خوانده شده")]
    Read  ,
    [Display(Name= "خوانده نشده")]
    Unread 
}