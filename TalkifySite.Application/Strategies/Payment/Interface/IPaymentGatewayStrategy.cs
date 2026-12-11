using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentRequest;

namespace TalkifySite.Application.Strategies.Payment.Interface;

public interface IPaymentGatewayStrategy
{
    Task<Result<PaymentRequestViewModel>> StartPay(StartPayViewModel paymentModel);

    Task<Result<VerifyPaymentViewModel>> VerifyPayment(PaymentCallbackViewModel callbackModel);
}