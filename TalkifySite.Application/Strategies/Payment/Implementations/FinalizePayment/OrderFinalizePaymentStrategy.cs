using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Models.PaymentRequest;
using TalkifySite.Application.Strategies.Payment.Interface;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentRequest;
using Microsoft.EntityFrameworkCore;

namespace TalkifySite.Application.Strategies.Payment.Implementations.FinalizePayment;

public class OrderFinalizePaymentStrategy(
    IPaymentRequestRepository paymentRequestRepository,
    IWalletTransactionRepository walletTransactionRepository,
    IWalletRepository walletRepository,
    IOrderService orderService,
    IOfficialInvoiceService officialInvoiceService,
    IPaymentSmsService paymentSmsService) : IFinalizePaymentStrategy
{
    public async Task<Result> FinalizePaymentAsync(VerifyPaymentViewModel request)
    {
        var paymentRequest = await paymentRequestRepository.FirstOrDefaultAsync(
            x => x.Id == request.PaymentRequestId);

        if (paymentRequest is null ||
            paymentRequest.Type == PaymentRequestType.Wallet ||
            request.RequestType != paymentRequest.Type)
        {
            return Result.Failure(
                ErrorMessages.PaymentDiscrepancyOfInformationError);
        }

        if (paymentRequest.Payed)
        {
            return paymentRequest.OrderId.HasValue
                ? Result.Success()
                : Result.Failure(
                    ErrorMessages.PaymentDiscrepancyOfInformationError);
        }

        if (paymentRequest.IsValidated ||
            paymentRequest.Price <= 0 ||
            paymentRequest.Price != request.Price ||
            string.IsNullOrWhiteSpace(request.RefId))
            
        {
            return Result.Failure(
                ErrorMessages.PaymentDiscrepancyOfInformationError);
        }

        var walletTransaction = await walletTransactionRepository.GetByIdAsync(
            paymentRequest.WalletTransactionId);

        if (walletTransaction is null ||
            walletTransaction.Type != WalletTransactionType.Deposit ||
            walletTransaction.Status != WalletTransactionStatus.Pending ||
            walletTransaction.Price != request.Price ||
            paymentRequest.Price != request.Price ||
            walletTransaction.WalletId != paymentRequest.WalletId ||
            walletTransaction.UserId != paymentRequest.UserId)
        {
            return Result.Failure(
                ErrorMessages.PaymentDiscrepancyOfInformationError);
        }

        var wallet = await walletRepository.GetByIdAsync(paymentRequest.WalletId);

        if (wallet is null || wallet.UserId != paymentRequest.UserId)
        {
            return Result.Failure(
                ErrorMessages.PaymentDiscrepancyOfInformationError);
        }

        walletTransaction.Status = WalletTransactionStatus.Successful;

        paymentRequest.IsValidated = true;
        paymentRequest.Payed = true;
        paymentRequest.RefId = request.RefId;
        paymentRequest.CardNumber = request.CardPan;

        // Step 1: the gateway already took the money, so save it to the wallet on its own first.
        // If creating the order fails afterwards, the user still has the money in their wallet.
        for (var attempt = 1; ; attempt++)
        {
            walletTransaction.BalanceBefore = wallet.Balance;
            wallet.Balance = walletTransaction.BalanceBefore + walletTransaction.Price;
            walletTransaction.BalanceAfter = wallet.Balance;

            try
            {
                await walletRepository.SaveChangesAsync();
                break;
            }
            catch (DbUpdateConcurrencyException ex)
                when (attempt < 3 && ex.Entries.All(e => e.Entity is Wallet))
            {
                // only the wallet balance moved (another purchase / charge): reload and add again.
                // a conflict on the payment request itself means someone else is finalizing it: stop.
                foreach (var entry in ex.Entries)
                    await entry.ReloadAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result.Failure(
                    ErrorMessages.PaymentDiscrepancyOfInformationError);
            }
        }

        // Step 2: create the order and take the order amount back out of the wallet.
        try
        {
            var isOfficialInvoice = paymentRequest.Type == PaymentRequestType.OfficialInvoice;
            var result = isOfficialInvoice
                ? await officialInvoiceService.CompleteAfterPaymentAsync(paymentRequest.Id)
                : await orderService.CreateAfterPaymentAsync(paymentRequest.Id);

            if (result.IsFailure)
                return await OrderFailedAsync(paymentRequest,
                    result.Message == ErrorMessages.OrderFailedPlaceTakenMoneyInWallet
                        ? result.Message
                        : ErrorMessages.OrderFailedMoneyInWallet);

            await paymentSmsService.SendAsync(paymentRequest, string.Format(isOfficialInvoice ? SmsMessages.OfficialInvoicePaymentSucceeded : SmsMessages.OrderPaymentSucceeded,
                paymentRequest.Price.ToToman().Trim(), paymentRequest.RefId));

            return result;
        }
        catch (DbUpdateConcurrencyException)
        {
            return await OrderFailedAsync(paymentRequest, ErrorMessages.OrderFailedMoneyInWallet);
        }
    }

    private async Task<Result> OrderFailedAsync(PaymentRequest paymentRequest, string message)
    {
        var isOfficialInvoice = paymentRequest.Type == PaymentRequestType.OfficialInvoice;
        await paymentSmsService.SendAsync(paymentRequest, string.Format(
            isOfficialInvoice ? SmsMessages.OfficialInvoiceFailedMoneyInWallet : SmsMessages.OrderFailedMoneyInWallet,
            paymentRequest.Price.ToToman().Trim(), paymentRequest.RefId));
        if (isOfficialInvoice) message = ErrorMessages.OfficialInvoiceFailedMoneyInWallet;

        return Result.Failure(message);
    }
}