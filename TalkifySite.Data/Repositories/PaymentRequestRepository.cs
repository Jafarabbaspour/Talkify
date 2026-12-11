using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.PaymentRequest;

namespace TalkifySite.Data.Repositories;

public class PaymentRequestRepository
    (TalkifySiteDbContext context)
    :EfRepository<PaymentRequest,Guid>(context),IPaymentRequestRepository;