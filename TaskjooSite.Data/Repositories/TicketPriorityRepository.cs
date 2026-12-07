using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.Ticket;
using TaskjooSite.Data.Repositories.Generics;

namespace TaskjooSite.Data.Repositories;

public class TicketPriorityRepository(TaskjooSiteDbContext context) : EfRepository<TicketPriority, short>(context), ITicketPriorityRepository{}