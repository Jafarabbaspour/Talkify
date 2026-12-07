using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.Ticket;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Admin.Ticket;

public class AdminFilterTicketsViewModel : BasePaging<AdminTicketViewModel>
{
    [FilterInput]
    [Display(Name = "موضوع")]
    public string? Title { get; set; }   
    
    [FilterInput]
    [Display(Name = "کاربر")]
    public int? UserId { get; set; }      
    
    [FilterInput]
    [Display(Name = "اولویت")]
    public int? PriorityId { get; set; }

    [FilterInput]
    [Display(Name = "وضعیت تیکت")]
    public FilterByTicketStatus TicketStatus { get; set; }    
    
    [FilterInput]
    [Display(Name = "مرتب سازی بر اساس")]   
    public FilterOrderBy FilterOrderBy { get; set; }
    
    [FilterInput]
    [Display(Name = "وضعیت حذف")]   
    public DeleteStatus DeleteStatus { get; set; }
}