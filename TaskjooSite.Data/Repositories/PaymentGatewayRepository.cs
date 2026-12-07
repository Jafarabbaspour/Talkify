using TaskjooSite.Data.Context;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.PaymentGateway;
using TopLearn.Domain.Contracts;

namespace TaskjooSite.Data.Repositories;

public class PaymentGatewayRepository(TaskjooSiteDbContext context):EfRepository<PaymentGateway,short>(context), IPaymentGatewayRepository;