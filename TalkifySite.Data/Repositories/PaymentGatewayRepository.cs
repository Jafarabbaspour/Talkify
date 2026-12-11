using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.PaymentGateway;
using TopLearn.Domain.Contracts;

namespace TalkifySite.Data.Repositories;

public class PaymentGatewayRepository(TalkifySiteDbContext context):EfRepository<PaymentGateway,short>(context), IPaymentGatewayRepository;