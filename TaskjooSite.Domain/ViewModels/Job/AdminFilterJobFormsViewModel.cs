using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Admin.Job;

public class AdminFilterJobFormsViewModel : BasePaging<AdminJobFormViewModel>
{
    
    [Display(Name="عنوان موقعیت شغلی"),FilterInput]
    public string? Title { get; set; }
    
    [Display(Name = "مرتب سازی بر اساس"), FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
    
    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
}