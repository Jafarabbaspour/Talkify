using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class ErrorPaymentViewModel
{
    public string Message { get; set; } = ErrorMessages.PaymentDiscrepancyOfInformationError;
}