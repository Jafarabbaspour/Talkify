using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.TicketMessage;

namespace TalkifySite.Domain.ViewModels.Admin.Ticket;

public class AdminUpdateTicketViewModel 
{
    public int Id { get; set; } 
    
    [Display(Name = "موضوع")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(60, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }
    
    [Display(Name = "اولویت")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public short PriorityId { get; set; }
}