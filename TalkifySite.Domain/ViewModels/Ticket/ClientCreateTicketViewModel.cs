using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.ViewModels.Client.TicketMessage;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Client.Ticket;

public class ClientCreateTicketViewModel
{
    [Display(Name = "موضوع")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(60, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }
    
    [Display(Name = "اولویت")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public short PriorityId { get; set; }

    public int UserId { get; set; } 
    
    public ClientCreateTicketMessageViewModel Message { get; set; } 
}