using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.Ticket;
using TaskjooSite.Data.Repositories.Generics;

namespace TaskjooSite.Data.Repositories;

public class TicketMessageRepository(TaskjooSiteDbContext context) : EfRepository<TicketMessage>(context), ITicketMessageRepository{}