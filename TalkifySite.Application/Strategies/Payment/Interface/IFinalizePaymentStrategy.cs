using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentRequest;

namespace TalkifySite.Application.Strategies.Payment.Interface;

public interface IFinalizePaymentStrategy
{
    Task<Result> FinalizePaymentAsync(VerifyPaymentViewModel request); 
}