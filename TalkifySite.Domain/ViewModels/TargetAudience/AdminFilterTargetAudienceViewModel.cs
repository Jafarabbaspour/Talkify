using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.License;

public class AdminFilterTargetAudienceViewModel:BasePaging<TargetAudienceViewModel>
{
    [Display(Name = "مرتب سازی بر اساس"), FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
    
    
    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
    [Display(Name="نام مشتری"), FilterInput]

    public string Title { get; set; }

}