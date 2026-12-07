using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Client.Ticket;

public class ClientFilterTicketsViewModel : BasePaging<ClientTicketViewModel>
{
    public int UserId { get; set; } 
}