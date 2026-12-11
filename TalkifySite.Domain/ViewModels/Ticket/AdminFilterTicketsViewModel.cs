using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.Ticket;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Admin.Ticket;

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