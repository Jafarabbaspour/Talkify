using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Client.Ticket;

public class ClientFilterTicketsViewModel : BasePaging<ClientTicketViewModel>
{
    public int UserId { get; set; } 
}