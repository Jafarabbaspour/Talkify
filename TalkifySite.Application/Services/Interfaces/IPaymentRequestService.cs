using TalkifySite.Domain.Models.PaymentRequest;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentRequest;

namespace TalkifySite.Application.Services.Interfaces;

public interface IPaymentRequestService
{

    Task<Result<AdminFilterPaymentRequestsViewModel>> FilterAsync(
        AdminFilterPaymentRequestsViewModel filter);

    Task<Result<AdminPaymentRequestDetailViewModel>> GetDetailAsync(Guid paymentRequestId);
    Task<Result<PaymentRequest>> VerifyInternal(PaymentCallbackViewModel model );
    Task<Result<ClientPaymentRequestViewModel>> GetByIdAsync(Guid id);
    Task<Result> ValidateForPayAsync(ValidatePaymentRequestViewModel model);

    /// <summary>Moves an unpaid request to the backup gateway. False when there is no other one to try.</summary>
    Task<bool> SwitchToBackupGatewayAsync(Guid paymentRequestId);

}