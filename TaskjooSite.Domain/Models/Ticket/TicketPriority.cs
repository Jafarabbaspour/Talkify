
using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Ticket;

public sealed class TicketPriority : BaseEntity<short>
{
    #region Properties

    public required string Title { get; set; }

    #endregion

    #region Relations

    public ICollection<Ticket> Tickets { get; set; }

    #endregion
}