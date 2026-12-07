using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.PaymentGateway;

namespace TopLearn.Domain.Contracts;

public interface IPaymentGatewayRepository:IEfRepository<PaymentGateway,short>;