using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Admin.SocialNetwork;

public class AdminFilterSocialMediaViewModel : BasePaging<AdminSocialMediaViewModel>
{
    [Display(Name = "عنوان")]
    [FilterInput]
    public string? Title { get; set; }
    
    [Display(Name = "مرتب سازی بر اساس")]
    [FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
}