using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Admin.TicketPriority;

public class AdminFilterTicketPrioritiesViewModel : BasePaging<AdminTicketPriorityViewModel>
{
    [FilterInput]
    [Display(Name = "عنوان")]
    public string? Title { get; set; }
    
    [FilterInput]
    [Display(Name = "مرتب سازی بر اساس")]      
    public FilterOrderBy FilterOrderBy { get; set; }
    
    [FilterInput]
    [Display(Name = "وضعیت حذف")]   
    public DeleteStatus DeleteStatus { get; set; }
}