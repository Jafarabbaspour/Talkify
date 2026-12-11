using TalkifySite.Domain.ViewModels.Client.TicketMessage;
using TalkifySite.Domain.ViewModels.Client.TicketPriority;
using TalkifySite.Domain.ViewModels.Client.User;
using TalkifySite.Domain.Enums.Ticket;

namespace TalkifySite.Domain.ViewModels.Client.Ticket;

public class ClientTicketViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public TicketStatus TicketStatus { get; set; }
    public bool ReadBySupporter { get; set; }
    public bool ReadByUser { get; set; }
    public DateTime CreatedDate { get; set; }
    /// <summary>Date of the newest message, or of the ticket when it has none.</summary>
    public DateTime LastActivityDate { get; set; }
    public bool IsDeleted { get; set; }
    public ClientTicketPriorityViewModel Priority { get; set; }
    public ClientUserViewModel User { get; set; }
    public List<ClientTicketMessageViewModel> Messages { get; set; }    
}