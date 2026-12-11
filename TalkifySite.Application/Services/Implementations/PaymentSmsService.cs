using Microsoft.Extensions.Logging;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.PaymentRequest;

namespace TalkifySite.Application.Services.Implementations;

public class PaymentSmsService(
    ISmsService smsService,
    IUserRepository userRepository,
    ILogger<PaymentSmsService> logger) : IPaymentSmsService
{
    private static readonly TimeSpan SmsWait = TimeSpan.FromSeconds(6);

    // shortcut: sent inside the request, one try; move to a background job if a slow SMS provider delays the result page
    public async Task SendAsync(PaymentRequest paymentRequest, string message)
    {
        try
        {
            var mobile = (await userRepository.FirstOrDefaultAsync(x => x.Id == paymentRequest.UserId && !x.IsDeleted))?.Mobile;
            if (string.IsNullOrWhiteSpace(mobile))
            {
                logger.LogWarning("No mobile number for the payment SMS of payment request {PaymentRequestId}", paymentRequest.Id);
                return;
            }

            // a slow SMS provider must not hold the buyer on the bank's return page: wait a few seconds, then let it finish alone
            var sending = smsService.SendSmsAsync(mobile, message);
            if (await Task.WhenAny(sending, Task.Delay(SmsWait)) != sending)
            {
                logger.LogWarning("Payment SMS of payment request {PaymentRequestId} is still sending after {Seconds}s", paymentRequest.Id, SmsWait.TotalSeconds);
                _ = sending.ContinueWith(t => logger.LogWarning(t.Exception, "Late payment SMS of {PaymentRequestId} failed", paymentRequest.Id), TaskContinuationOptions.OnlyOnFaulted);
                return;
            }

            var result = await sending;
            if (result.IsFailure)
                logger.LogWarning("Payment SMS of payment request {PaymentRequestId} was not sent: {Reason}", paymentRequest.Id, result.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Payment SMS of payment request {PaymentRequestId} failed", paymentRequest.Id);
        }
    }
}
