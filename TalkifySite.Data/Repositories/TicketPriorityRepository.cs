using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Ticket;
using TalkifySite.Data.Repositories.Generics;

namespace TalkifySite.Data.Repositories;

public class TicketPriorityRepository(TalkifySiteDbContext context) : EfRepository<TicketPriority, short>(context), ITicketPriorityRepository{}