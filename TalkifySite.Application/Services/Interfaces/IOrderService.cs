using TalkifySite.Application.DTOs.Payment;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Order;

namespace TalkifySite.Application.Services.Interfaces;

public interface IOrderService
{
    #region Admin

    Task<Result<AdminFilterOrdersViewModel>> FilterAsync(AdminFilterOrdersViewModel filter);
    Task<Result<OrderDetailViewModel>> GetDetailAsync(int orderId);

    #endregion

    #region Userpanel

    Task<List<ClientOrderViewModel>> GetUserOrdersAsync(int userId);
    Task<Result<ClientOrderViewModel>> GetUserOrderAsync(int userId, int orderId);

    /// <summary>The checkout page: the price the buyer will pay today, with the code applied when it is valid.</summary>
    Task<Result<CheckoutQuoteViewModel>> QuoteAsync(int userId, int planItemId, string? discountCode, bool withTax = false);

    /// <summary>Pays from the wallet balance and activates the plan at once.</summary>
    Task<Result> BuyWithWalletAsync(int userId, int planItemId, string? discountCode, string? ip, bool withTax = false);

    /// <summary>Opens a payment request for the gateway; the plan is activated after the bank confirms (<see cref="CreateAfterPaymentAsync"/>).</summary>
    Task<Result<RegisterChargeWalletDto>> CreateGatewayPaymentAsync(int userId, int planItemId, string? discountCode, short gatewayId, string? ip, bool useWallet = false, bool withTax = false);

    #endregion

    /// <summary>After the bank: the money is already in the wallet, so take the price out and activate the plan.</summary>
    Task<Result> CreateAfterPaymentAsync(Guid paymentRequestId);
}
