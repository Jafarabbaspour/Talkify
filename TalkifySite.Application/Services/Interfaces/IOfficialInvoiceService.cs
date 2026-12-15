using TalkifySite.Application.DTOs.Payment;
using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Order;
using TalkifySite.Domain.ViewModels.Setting;

namespace TalkifySite.Application.Services.Interfaces;

public interface IOfficialInvoiceService
{
    /// <summary>Sets OfficialInvoice on each order that has a request or may get one.</summary>
    Task FillAsync(int userId, IReadOnlyCollection<ClientOrderViewModel> orders);

    Task<Result<OfficialInvoiceQuoteViewModel>> QuoteAsync(int userId, int orderId);

    /// <summary>Pays the fee from the wallet and files the request; a fee of 0 just files it.</summary>
    Task<Result> PayWithWalletAsync(int userId, int orderId, string? ip);

    Task<Result<RegisterChargeWalletDto>> CreateGatewayPaymentAsync(int userId, int orderId, short gatewayId, string? ip, bool useWallet = false);

    Task<Result> CompleteAfterPaymentAsync(Guid paymentRequestId);

    /// <summary>A pre-invoice, receipt or official invoice: seller from the tax info, buyer from the user.</summary>
    Task<byte[]> RenderAsync(int userId, InvoiceDocument paper);

    Task<TaxDetailsViewModel> GetBuyerDetailsAsync(int userId);

    Task SaveBuyerDetailsAsync(int userId, TaxDetailsViewModel details);

    Task<Result> GenerateAsync(int id);
    Task GeneratePendingAsync();

    /// <summary>The buyer's one download.</summary>
    Task<Result<(byte[] Pdf, string TrackingCode)>> DownloadAsync(int userId, int id);

    Task<AdminFilterOfficialInvoiceViewModel> FilterAsync(AdminFilterOfficialInvoiceViewModel filter);
}
