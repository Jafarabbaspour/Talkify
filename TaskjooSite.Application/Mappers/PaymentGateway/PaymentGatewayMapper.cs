using TaskjooSite.Domain.Enums.PaymentGateway;
using TaskjooSite.Domain.ViewModels.PaymentGateway;

namespace TaskjooSite.Application.Mappers.PaymentGateway;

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
            IsDeleted = model.IsDeleted,
            Title = model.Title
        };

    public static Domain.Models.PaymentGateway.PaymentGateway ToPaymentGateway(
        this AdminSideCreatePaymentGatewayViewModel model) =>
        new()
        {
            Title = model.Title,
            AdditionalData = model.AdditionalData,
            GatewayType = model.GatewayType,
            MerchantId = model.MerchantId,
            TerminalId = model.TerminalId,
            IsDefault = model.GatewayStatus==GatewayStatus.Default,
            
        };

    public static AdminSideUpdatePaymentGatewayViewModel ToAdminSideUpdatePaymentGatewayViewModel(
        this Domain.Models.PaymentGateway.PaymentGateway model) =>
        new()
        {
            Id = model.Id,
            TerminalId = model.TerminalId,
            GatewayType = model.GatewayType,
            MerchantId = model.MerchantId,
            AdditionalData = model.AdditionalData,
            ImageName = model.Image,
            Title = model.Title,
            GatewayStatus = model.IsDefault ?GatewayStatus.Default : GatewayStatus.Other,

        };

    public static void UpdatePaymentGateWay(this AdminSideUpdatePaymentGatewayViewModel model,
        Domain.Models.PaymentGateway.PaymentGateway gateway)
    {
        gateway.Title = model.Title;
        gateway.TerminalId = model.TerminalId;
        gateway.MerchantId = model.MerchantId;
        gateway.AdditionalData = model.AdditionalData;
        gateway.GatewayType = model.GatewayType;
        gateway.IsDefault = model.GatewayStatus == GatewayStatus.Default;
    }
}
