using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.PaymentRequest;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentRequest;
using Microsoft.EntityFrameworkCore;

using PaymentRequestEntity = TalkifySite.Domain.Models.PaymentRequest.PaymentRequest;

namespace TalkifySite.Application.Services.Implementations;

public class PaymentRequestService(
    IPaymentRequestRepository paymentRequestRepository,
    IPaymentGatewayRepository paymentGatewayRepository)
    : IPaymentRequestService
{
    public async Task<Result<AdminFilterPaymentRequestsViewModel>> FilterAsync(
        AdminFilterPaymentRequestsViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<PaymentRequestEntity>();
        var orders = Filter.GenerateOrders<PaymentRequestEntity>();

        #region Filter

        if (!string.IsNullOrWhiteSpace(filter.TrackingCode))
        {
            var trackingCode = $"%{filter.TrackingCode.Trim()}%";

            conditions.Add(x =>
                EF.Functions.Like(x.WalletTransaction.TrackingCode, trackingCode));
        }

        if (filter.UserId is not null)
            conditions.Add(x => x.UserId == filter.UserId);

        if (filter.GatewayId is not null)
            conditions.Add(x => x.GatewayId == filter.GatewayId);

        if (filter.Type is not null)
            conditions.Add(x => x.Type == filter.Type);

        if (filter.Payed is not null)
            conditions.Add(x => x.Payed == filter.Payed);

        if (filter.FromDate is not null)
            conditions.Add(x => x.CreatedDate >= filter.FromDate);

        if (filter.ToDate is not null)
            conditions.Add(x => x.CreatedDate <= filter.ToDate);

        orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);

        #endregion

        await paymentRequestRepository.FilterAsync(
            filter,
            conditions,
            PaymentRequestMapper.MapToAdminPaymentRequestViewModel,
            orders);

        return filter;
    }

    public async Task<Result<AdminPaymentRequestDetailViewModel>> GetDetailAsync(
        Guid paymentRequestId)
    {
        if (paymentRequestId == Guid.Empty)
            return Result.Failure<AdminPaymentRequestDetailViewModel>(
                ErrorMessages.BadRequestError);

        var includes = new[]
        {
            nameof(PaymentRequestEntity.WalletTransaction),
            nameof(PaymentRequestEntity.User),
            nameof(PaymentRequestEntity.Gateway)
        };

        var paymentRequest = await paymentRequestRepository.FirstOrDefaultAsync(
            x => x.Id == paymentRequestId,
            includes: includes);

        if (paymentRequest is null)
            return Result.Failure<AdminPaymentRequestDetailViewModel>(
                ErrorMessages.NotFoundError);

        var model = PaymentRequestMapper
            .MapToAdminPaymentRequestDetailViewModel
            .Compile()(paymentRequest);

        return model;
    }
    
    public async Task<Result<PaymentRequestEntity>> VerifyInternal(
        PaymentCallbackViewModel model)
    {
        if (model is null || model.PaymentId == Guid.Empty)
        {
            return Result.Failure<PaymentRequestEntity>(
                ErrorMessages.PaymentDiscrepancyOfInformationError);
        }

        var paymentRequest = await paymentRequestRepository.FirstOrDefaultAsync(
            s => s.Id == model.PaymentId);

        if (paymentRequest is null)
        {
            return Result.Failure<PaymentRequestEntity>(
                ErrorMessages.PaymentDiscrepancyOfInformationError);
        }

        var expectedPrice = (long)paymentRequest.Price.ConvertToRial();
        var receivedPrice = (long)model.Price;

        if (paymentRequest.Payed ||
            paymentRequest.IsValidated ||
            paymentRequest.Price <= 0 ||
            expectedPrice != receivedPrice)
        {
            return Result.Failure<PaymentRequestEntity>(
                ErrorMessages.PaymentDiscrepancyOfInformationError);
        }

        return paymentRequest;
    }
    public async Task<Result<ClientPaymentRequestViewModel>> GetByIdAsync(Guid id)
    {
        string[] includes = [nameof(PaymentRequestEntity.Gateway)];
        var paymentRequest = await paymentRequestRepository.GetByIdAsync(id, default, includes);

        if (paymentRequest == null)
            return Result.Failure<ClientPaymentRequestViewModel>(ErrorMessages.RequestPaymentNotFoundError);

        return paymentRequest.ToClientPaymentRequestViewModel();
    }
    
    public async Task<bool> SwitchToBackupGatewayAsync(Guid paymentRequestId)
    {
        var paymentRequest = await paymentRequestRepository.GetByIdAsync(paymentRequestId);
        if (paymentRequest is null || paymentRequest.Payed)
            return false;

        var backup = await paymentGatewayRepository.FirstOrDefaultAsync(g =>
            g.IsBackup && !g.IsDeleted && g.Id != paymentRequest.GatewayId);
        if (backup is null)
            return false;

        paymentRequest.GatewayId = backup.Id;
        paymentRequest.Gateway = backup;
        await paymentRequestRepository.SaveChangesAsync();
        return true;
    }

    public async Task<Result> ValidateForPayAsync(ValidatePaymentRequestViewModel model)
    {
        if (model is null || model.RequestPaymentId == Guid.Empty)
            return Result.Failure(ErrorMessages.BadRequestError);

        var paymentRequest = await paymentRequestRepository.FirstOrDefaultAsync(
            rp => rp.Id == model.RequestPaymentId,
            null,
            default,
            nameof(PaymentRequestEntity.WalletTransaction));

        if (paymentRequest is null)
            return Result.Failure(ErrorMessages.RequestPaymentNotFoundError);

        if (paymentRequest.Payed ||
            paymentRequest.IsValidated ||
            paymentRequest.Price <= 0)
        {
            return Result.Failure(ErrorMessages.BadRequestError);
        }

        var transaction = paymentRequest.WalletTransaction;

        if (transaction is null ||
            transaction.Type != WalletTransactionType.Deposit ||
            transaction.Status != WalletTransactionStatus.Pending ||
            transaction.Price != paymentRequest.Price ||
            transaction.WalletId != paymentRequest.WalletId ||
            transaction.UserId != paymentRequest.UserId ||
            (transaction.ExpireTime.HasValue &&
             transaction.ExpireTime.Value <= DateTime.Now))
        {
            return Result.Failure(ErrorMessages.BadRequestError);
        }

        return Result.Success(SuccessMessages.SuccessfullyDone);
    }
    
}