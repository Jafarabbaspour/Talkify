using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.PaymentRequest;

namespace TalkifySite.Domain.Contracts;

public interface IPaymentRequestRepository:IEfRepository<PaymentRequest,Guid>;