using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.Ticket;

namespace TaskjooSite.Domain.Contracts;

public interface ITicketPriorityRepository : IEfRepository<TicketPriority, short>;