using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.PaymentGateway;

namespace TopLearn.Domain.Contracts;

public interface IPaymentGatewayRepository:IEfRepository<PaymentGateway,short>;