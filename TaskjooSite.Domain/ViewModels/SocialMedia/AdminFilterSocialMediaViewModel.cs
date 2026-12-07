using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Admin.SocialNetwork;

public class AdminFilterSocialMediaViewModel : BasePaging<AdminSocialMediaViewModel>
{
    [Display(Name = "عنوان")]
    [FilterInput]
    public string? Title { get; set; }
    
    [Display(Name = "مرتب سازی بر اساس")]
    [FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
}