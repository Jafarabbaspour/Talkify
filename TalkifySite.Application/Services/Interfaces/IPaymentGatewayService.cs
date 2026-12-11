

using TalkifySite.Domain.Enums.PaymentGateway;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentGateway;

namespace TalkifySite.Application.Services.Interfaces;

public interface IPaymentGatewayService
{
    Task<AdminSideFilterPaymentGatewayViewModel> AdminFilterAsync(AdminSideFilterPaymentGatewayViewModel filter);

    Task<Result> CreateGatewayAsync(AdminSideCreatePaymentGatewayViewModel model);

    Task<Result<AdminSideUpdatePaymentGatewayViewModel>> FillModelForEditAsync(short id);

    Task<Result> UpdateGatewayAsync(AdminSideUpdatePaymentGatewayViewModel model);

    Task<Result> DeleteOrRecoverGatewayAsync(short id);

    Task<Result> MarkGatewayAsDefault(short id);

    Task<Result> MarkGatewayAsBackup(short id);
    
    Task<PaymentGatewayViewModel?> GetPaymentGatewayByTypeAsync(PaymentGatewayType type); 
    Task<PaymentGatewayInfoViewModel> GetDefaultGateway();

    /// <summary>Gateways a customer may pay with: active ones, the default first.</summary>
    Task<List<PaymentGatewayInfoViewModel>> GetActiveGatewaysAsync(); 

}