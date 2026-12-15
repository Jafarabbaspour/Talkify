using TalkifySite.Domain.Enums.PaymentGateway;
using TalkifySite.Domain.ViewModels.PaymentGateway;

namespace TalkifySite.Application.Mappers.PaymentGateway;

public static class PaymentGatewayMapper
{
    public static AdminSidePaymentGatewayViewModel ToAdminSidePaymentGatewayViewModel(
        this Domain.Models.PaymentGateway.PaymentGateway model) =>
        new()
        {
            Id = model.Id,
            GatewayType = model.GatewayType,
            Image = model.Image,
            IsDefault = model.IsDefault,
            IsActive = model.IsActive,
            IsDeleted = model.IsDeleted,
            Title = model.Title
        };

    public static Domain.Models.PaymentGateway.PaymentGateway ToPaymentGateway(
        this AdminSideCreatePaymentGatewayViewModel model) =>
        new()
        {
            Title = model.Title,
            GatewayType = model.GatewayType,
            MerchantId = model.MerchantId,
            TerminalId = model.TerminalId,
            IsActive = model.IsActive,
        };

    public static AdminSideUpdatePaymentGatewayViewModel ToAdminSideUpdatePaymentGatewayViewModel(
        this Domain.Models.PaymentGateway.PaymentGateway model) =>
        new()
        {
            Id = model.Id,
            TerminalId = model.TerminalId,
            GatewayType = model.GatewayType,
            MerchantId = model.MerchantId,
            ImageName = model.Image,
            Title = model.Title,
            IsActive = model.IsActive,
            GatewayStatus = model.IsDefault ? GatewayStatus.Default : GatewayStatus.Other,

        };

    public static void UpdatePaymentGateWay(this AdminSideUpdatePaymentGatewayViewModel model,
        Domain.Models.PaymentGateway.PaymentGateway gateway)
    {
        gateway.Title = model.Title;
        gateway.TerminalId = model.TerminalId;
        gateway.MerchantId = model.MerchantId;
        gateway.IsActive = model.IsActive;
        gateway.GatewayType = model.GatewayType;
    }
    
     internal static PaymentGatewayViewModel MapToGatewayViewModel(
            this Domain.Models.PaymentGateway.PaymentGateway model)
            => new()
            {
                MerchantId = model.MerchantId,
                TerminalId = model.TerminalId,
                GatewayType = model.GatewayType,
            };
}
