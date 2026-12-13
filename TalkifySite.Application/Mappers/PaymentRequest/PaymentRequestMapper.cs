using System.Linq.Expressions;
using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Extensions;
using TalkifySite.Domain.ViewModels.PaymentRequest;
using PaymentRequestEntity = TalkifySite.Domain.Models.PaymentRequest.PaymentRequest;
namespace TalkifySite.Application.Mappers.PaymentRequest;

public static class PaymentRequestMapper
{
    public static Expression<Func<PaymentRequestEntity, PaymentRequestListViewModel>>
        MapToPaymentRequestListViewModel => request => new()
        {
            Id = request.Id,
            Type = request.Type,
            Price = request.Price,
            WalletPaymentAmount = request.WalletPaymentAmount,
            IsValidated = request.IsValidated,
            Payed = request.Payed,
            CardNumber = request.CardNumber,
            CreatedDate = request.CreatedDate
        };

    public static Expression<Func<PaymentRequestEntity, PaymentRequestDetailViewModel>>
        MapToPaymentRequestDetailViewModel => request => new()
        {
            Id = request.Id,
            Type = request.Type,
            Price = request.Price,
            WalletPaymentAmount = request.WalletPaymentAmount,
            IsValidated = request.IsValidated,
            Payed = request.Payed,
            CardNumber = request.CardNumber,
            GatewayRequestPaymentResult = request.GatewayRequestPaymentResult,
            GatewayCallbackResult = request.GatewayCallbackResult,
            GatewayVerifyResult = request.GatewayVerifyResult,
            CreatedDate = request.CreatedDate
        };

    public static Expression<Func<PaymentRequestEntity, AdminPaymentRequestViewModel>>
        MapToAdminPaymentRequestViewModel => request => new()
        {
            Id = request.Id,
            TrackingCode = request.WalletTransaction.TrackingCode,

            UserFullName = request.User != null
                ? (request.User.FirstName + " " + request.User.LastName).Trim()
                : null,

            GatewayTitle = request.Gateway.Title,

            Type = request.Type,
            Price = request.Price,
            WalletPaymentAmount = request.WalletPaymentAmount,
            IsValidated = request.IsValidated,
            Payed = request.Payed,
            CreatedDate = request.CreatedDate
        };

    public static Expression<Func<PaymentRequestEntity, AdminPaymentRequestDetailViewModel>>
        MapToAdminPaymentRequestDetailViewModel => request => new()
        {
            Id = request.Id,
            TrackingCode = request.WalletTransaction.TrackingCode,

            UserFullName = request.User != null
                ? (request.User.FirstName + " " + request.User.LastName).Trim()
                : null,

            GatewayTitle = request.Gateway.Title,

            Type = request.Type,
            Price = request.Price,
            WalletPaymentAmount = request.WalletPaymentAmount,
            IsValidated = request.IsValidated,
            Payed = request.Payed,

            CardNumber = request.CardNumber,
            PaymentToken = request.PaymentToken,

            GatewayRequestPaymentResult = request.GatewayRequestPaymentResult,
            GatewayCallbackResult = request.GatewayCallbackResult,
            GatewayVerifyResult = request.GatewayVerifyResult,

            OrderId = request.OrderId,
            WalletTransactionId = request.WalletTransactionId,
            CreatedDate = request.CreatedDate
        };
    
    public static ClientPaymentRequestViewModel ToClientPaymentRequestViewModel(
        this TalkifySite.Domain.Models.PaymentRequest.PaymentRequest paymentRequest) =>
        new()
        {
            UserId = paymentRequest.UserId,
            OrderId = paymentRequest.OrderId,
            WalletId = paymentRequest.WalletId,
            GatewayId = paymentRequest.GatewayId,
            GatewayType = paymentRequest.Gateway.GatewayType,
            Price = paymentRequest.Price,
            Type = paymentRequest.Type,
            Id = paymentRequest.Id,
            IsValidated = paymentRequest.IsValidated,
            IsProcessed = paymentRequest.Payed,
            RefId = paymentRequest.RefId
        };
}