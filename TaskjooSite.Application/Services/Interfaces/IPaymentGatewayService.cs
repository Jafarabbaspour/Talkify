

using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.PaymentGateway;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IPaymentGatewayService
{
    Task<AdminSideFilterPaymentGatewayViewModel> AdminFilterAsync(AdminSideFilterPaymentGatewayViewModel filter);

    Task<Result> CreateGatewayAsync(AdminSideCreatePaymentGatewayViewModel model);

    Task<Result<AdminSideUpdatePaymentGatewayViewModel>> FillModelForEditAsync(short id);

    Task<Result> UpdateGatewayAsync(AdminSideUpdatePaymentGatewayViewModel model);

    Task<Result> DeleteOrRecoverGatewayAsync(short id);

    Task<Result> MarkGatewayAsDefault(short id);
}