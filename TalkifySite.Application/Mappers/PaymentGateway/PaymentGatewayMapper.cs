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
            IsBackup = model.IsBackup,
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
            IsActive = true, // admin switches a gateway off by deleting it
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
            GatewayStatus = model.IsDefault ? GatewayStatus.Default
                : model.IsBackup ? GatewayStatus.Backup
                : GatewayStatus.Other,

        };

    public static void UpdatePaymentGateWay(this AdminSideUpdatePaymentGatewayViewModel model,
        Domain.Models.PaymentGateway.PaymentGateway gateway)
    {
        gateway.Title = model.Title;
        gateway.TerminalId = model.TerminalId;
        gateway.MerchantId = model.MerchantId;
        gateway.AdditionalData = model.AdditionalData;
        gateway.GatewayType = model.GatewayType;
    }
    
     internal static PaymentGatewayViewModel MapToGatewayViewModel(
            this Domain.Models.PaymentGateway.PaymentGateway model)
            => new()
            {
                MerchantId = model.MerchantId,
                TerminalId = model.TerminalId,
                AdditionalData = model.AdditionalData,
                GatewayType = model.GatewayType,
            };
}
