using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Ticket;

namespace TalkifySite.Domain.Contracts;

public interface ITicketPriorityRepository : IEfRepository<TicketPriority, short>;