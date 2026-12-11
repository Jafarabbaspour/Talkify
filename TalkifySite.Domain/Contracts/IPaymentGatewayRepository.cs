using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.PaymentGateway;

namespace TalkifySite.Domain.Contracts;

public interface IPaymentGatewayRepository:IEfRepository<PaymentGateway,short>;