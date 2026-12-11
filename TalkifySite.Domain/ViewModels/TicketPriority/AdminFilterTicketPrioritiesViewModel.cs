using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Admin.TicketPriority;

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