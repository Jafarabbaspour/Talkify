using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Order;

namespace TalkifySite.Data.Repositories;

public class OfficialInvoiceRepository(TalkifySiteDbContext context) : EfRepository<OfficialInvoice>(context), IOfficialInvoiceRepository;
