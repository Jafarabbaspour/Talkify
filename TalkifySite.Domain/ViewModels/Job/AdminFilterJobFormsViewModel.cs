using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Admin.Job;

public class AdminFilterJobFormsViewModel : BasePaging<AdminJobFormViewModel>
{
    
    [Display(Name="عنوان موقعیت شغلی"),FilterInput]
    public string? Title { get; set; }
    
    [Display(Name = "مرتب سازی بر اساس"), FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
    
    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
}