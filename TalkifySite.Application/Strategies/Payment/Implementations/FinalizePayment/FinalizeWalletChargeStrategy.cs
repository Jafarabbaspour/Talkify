using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Strategies.Payment.Interface;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentRequest;
using Microsoft.EntityFrameworkCore;

namespace TalkifySite.Application.Strategies.Payment.Implementations.FinalizePayment;

public class FinalizeWalletChargeStrategy(
    IPaymentRequestRepository paymentRequestRepository ,
    IWalletRepository walletRepository ,
    IWalletTransactionRepository walletTransactionRepository,
    IPaymentSmsService paymentSmsService) : IFinalizePaymentStrategy
{
    public async Task<Result> FinalizePaymentAsync(VerifyPaymentViewModel request)
    {
        var paymentRequest = await paymentRequestRepository.FirstOrDefaultAsync(
            s => s.Id == request.PaymentRequestId);

        if (paymentRequest == null)
            return Result.Failure(ErrorMessages.PaymentDiscrepancyOfInformationError);

        if (paymentRequest.Type != PaymentRequestType.Wallet ||
            request.RequestType != PaymentRequestType.Wallet)
        {
            return Result.Failure(ErrorMessages.PaymentDiscrepancyOfInformationError);
        }
        
        if (paymentRequest.Payed)
        {
            return paymentRequest.IsValidated
                ? Result.Success()
                : Result.Failure(
                    ErrorMessages.PaymentDiscrepancyOfInformationError);
        }

        var walletTransaction = await walletTransactionRepository.GetByIdAsync(
            paymentRequest.WalletTransactionId);

        if (walletTransaction == null ||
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
        
        if (string.IsNullOrWhiteSpace(request.RefId))
        {
            return Result.Failure(
                ErrorMessages.PaymentDiscrepancyOfInformationError);
        }
        
        var wallet = await walletRepository.GetByIdAsync(paymentRequest.WalletId);

        if (wallet == null)
            return Result.Failure(ErrorMessages.PaymentDiscrepancyOfInformationError);

        if (wallet.UserId != paymentRequest.UserId)
        {
            return Result.Failure(ErrorMessages.PaymentDiscrepancyOfInformationError);
        }
        
        if (walletTransaction.WalletId != wallet.Id)
        {
            return Result.Failure(
                ErrorMessages.PaymentDiscrepancyOfInformationError);
        }
        
        walletTransaction.Status = WalletTransactionStatus.Successful;
        
        
        paymentRequest.IsValidated = true;
        paymentRequest.Payed = true;
        paymentRequest.RefId = request.RefId;
        paymentRequest.CardNumber = request.CardPan;
        
        
        for (var attempt = 1; ; attempt++)
        {
            walletTransaction.BalanceBefore = wallet.Balance;
            wallet.Balance = walletTransaction.BalanceBefore + walletTransaction.Price;
            walletTransaction.BalanceAfter = wallet.Balance;

            try
            {
                await paymentRequestRepository.SaveChangesAsync();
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

        await paymentSmsService.SendAsync(paymentRequest, string.Format(SmsMessages.WalletChargeSucceeded,
            paymentRequest.Price.ToToman().Trim(), paymentRequest.RefId));

        return Result.Success();
    }
}