using TalkifySite.Domain.Models.PaymentRequest;

namespace TalkifySite.Application.Services.Interfaces;

public interface IPaymentSmsService
{
    /// <summary>Tells the payer about the result. Never throws: a failed SMS must not undo a finished payment.</summary>
    Task SendAsync(PaymentRequest paymentRequest, string message);
}
