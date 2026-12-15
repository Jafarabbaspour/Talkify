using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class ErrorPaymentViewModel
{
    public string Message { get; set; } = ErrorMessages.PaymentDiscrepancyOfInformationError;

    /// <summary>Known once the payment request was found; the page offers the matching retry.</summary>
    public Enums.Payment.PaymentRequestType? Type { get; set; }
}