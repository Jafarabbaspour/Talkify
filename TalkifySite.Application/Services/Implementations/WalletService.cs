using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.DTOs.Payment;
using TalkifySite.Application.Generators;
using TalkifySite.Application.Mappers.Wallets;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Models.PaymentRequest;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Wallet;

namespace TalkifySite.Application.Services.Implementations;

public class WalletService(
    IWalletRepository walletRepository,
    IWalletTransactionRepository walletTransactionRepository,
    IWalletTransactionAuditRepository walletTransactionAuditRepository,
    IPaymentRequestRepository paymentRequestRepository,
    IPaymentGatewayRepository paymentGatewayRepository)
    : IWalletService
{
    private const decimal MaxDeposit = 1_000_000_000;

    #region Admin

    public async Task<Result<AdminFilterWalletTransactionsViewModel>> FilterAsync(AdminFilterWalletTransactionsViewModel filter)
    {
        filter ??= new();
        var conditions = Filter.GenerateConditions<WalletTransaction>();
        var orders = Filter.GenerateOrders<WalletTransaction>();

        conditions.Add(x => !x.IsDeleted);
        if (filter.Type is not null) conditions.Add(x => x.Type == filter.Type);
        if (filter.Status is not null) conditions.Add(x => x.Status == filter.Status);
        if (filter.UserId is not null) conditions.Add(x => x.UserId == filter.UserId);
        if (!string.IsNullOrWhiteSpace(filter.TrackingCode))
        {
            var code = $"%{filter.TrackingCode.Trim()}%";
            conditions.Add(x => EF.Functions.Like(x.TrackingCode, code));
        }
        if (filter.PriceFrom is not null) conditions.Add(x => x.Price >= filter.PriceFrom);
        if (filter.PriceTo is not null) conditions.Add(x => x.Price <= filter.PriceTo);
        AddDates(filter.FromDate, filter.ToDate, conditions);
        orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);

        await walletTransactionRepository.FilterAsync(filter, conditions, WalletMapper.MapToAdminWalletTransactionViewModel, orders);
        return filter;
    }

    public async Task<Result> CreateAsync(AdminCreateWalletTransactionViewModel model)
    {
        if (model is null || model.Price <= 0 || model.Price > MaxDeposit || model.AdminUserId <= 0 || model.UserId <= 0 || !Enum.IsDefined(model.Type))
            return Result.Failure(ErrorMessages.BadRequestError);

        var wallet = await walletRepository.GetOrCreateAsync(model.UserId);

        // one UPDATE that moves the money, so a parallel purchase cannot be overwritten
        if (model.Type == WalletTransactionType.Withdrawal)
        {
            if (!await walletRepository.TryDebitAsync(wallet.Id, model.Price))
                return Result.Failure("موجودی کیف پول برای این برداشت کافی نیست.");
        }
        else
            await walletRepository.CreditAsync(wallet.Id, model.Price);

        var after = await walletRepository.GetBalanceAsync(wallet.Id);
        var transaction = model.MapToWalletTransaction(wallet, ShortLinkGenerators.GenerateBuyPlanTrackingCode());
        transaction.Case = WalletTransactionCase.OtherCase;
        transaction.BalanceAfter = after;
        transaction.BalanceBefore = model.Type == WalletTransactionType.Deposit ? after - model.Price : after + model.Price;
        await walletTransactionRepository.InsertAsync(transaction);
        await walletRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    public async Task<Result> ChangeTransactionStatusAsync(AdminChangeWalletTransactionStatusViewModel model)
    {
        if (model is null || model.WalletTransactionId <= 0 || model.AdminUserId <= 0 || string.IsNullOrWhiteSpace(model.Description) || !Enum.IsDefined(model.Status))
            return Result.Failure(ErrorMessages.BadRequestError);

        var transaction = await walletTransactionRepository.FirstOrDefaultAsync(x => x.Id == model.WalletTransactionId);
        if (transaction is null) return Result.Failure(ErrorMessages.NotFoundError);
        if (transaction.Status == model.Status) return Result.Failure(ErrorMessages.BadRequestError);

        var wallet = await walletRepository.FirstOrDefaultAsync(x => x.Id == transaction.WalletId);
        if (wallet is null) return Result.Failure(ErrorMessages.NotFoundError);

        var changed = await walletTransactionRepository.RunExclusiveAsync($"wallet-tx-{transaction.Id}", async () =>
        {
            // read again under the lock: another admin may have changed it a moment ago
            var oldStatus = await walletTransactionRepository.GetStatusAsync(transaction.Id);
            if (oldStatus != transaction.Status || oldStatus == model.Status)
                return Result.Failure(ErrorMessages.BadRequestError);

            // undo what the old status did to the balance, then apply what the new one does
            var undo = oldStatus == WalletTransactionStatus.Successful
                ? (transaction.Type == WalletTransactionType.Deposit ? -transaction.Price : transaction.Price) : 0;
            var apply = model.Status == WalletTransactionStatus.Successful
                ? (transaction.Type == WalletTransactionType.Deposit ? transaction.Price : -transaction.Price) : 0;
            var delta = undo + apply;

            var before = await walletRepository.GetBalanceAsync(wallet.Id);
            if (delta < 0 && !await walletRepository.TryDebitAsync(wallet.Id, -delta))
                return Result.Failure(ErrorMessages.BadRequestError);
            if (delta > 0) await walletRepository.CreditAsync(wallet.Id, delta);
            var after = await walletRepository.GetBalanceAsync(wallet.Id);

            transaction.Status = model.Status;
            transaction.BalanceBefore = before;
            transaction.BalanceAfter = after;
            walletTransactionRepository.Update(transaction);

            await walletTransactionAuditRepository.InsertAsync(new WalletTransactionAudit
            {
                WalletTransactionId = transaction.Id, AdminUserId = model.AdminUserId, OldStatus = oldStatus, NewStatus = model.Status,
                BalanceBefore = before, BalanceAfter = after, Description = model.Description.Trim(), IP = model.IP, UserAgent = model.UserAgent
            });
            await walletTransactionRepository.SaveChangesAsync();
            return Result.Success();
        }, r => r.IsSuccess);
        if (changed.IsFailure) return changed;

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    #endregion

    #region Userpanel

    public async Task<Result<ClientFilterWalletTransactionsViewModel>> FilterAsync(ClientFilterWalletTransactionsViewModel filter)
    {
        if (filter is null || filter.UserId <= 0) return Result.Failure<ClientFilterWalletTransactionsViewModel>(ErrorMessages.BadRequestError);

        var conditions = Filter.GenerateConditions<WalletTransaction>();
        var orders = Filter.GenerateOrders<WalletTransaction>();

        conditions.Add(x => !x.IsDeleted && x.UserId == filter.UserId);
        if (filter.Type is not null) conditions.Add(x => x.Type == filter.Type);
        // a charge that was never paid (the user closed the bank page) is noise in the user's list
        if (filter.Status is not null) conditions.Add(x => x.Status == filter.Status);
        else conditions.Add(x => x.Status == WalletTransactionStatus.Successful);
        if (!string.IsNullOrWhiteSpace(filter.TrackingCode))
        {
            var code = $"%{filter.TrackingCode.Trim()}%";
            conditions.Add(x => EF.Functions.Like(x.TrackingCode, code));
        }
        if (filter.PriceFrom is not null) conditions.Add(x => x.Price >= filter.PriceFrom);
        if (filter.PriceTo is not null) conditions.Add(x => x.Price <= filter.PriceTo);
        AddDates(filter.FromDate, filter.ToDate, conditions);
        orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);

        await walletTransactionRepository.FilterAsync(filter, conditions, WalletMapper.MapToWalletTransactionListViewModel, orders);
        return filter;
    }

    public async Task<WalletViewModel> GetWalletAsync(int userId)
    {
        var wallet = await walletRepository.FirstOrDefaultAsync(x => x.UserId == userId);
        return new WalletViewModel { Id = wallet?.Id ?? 0, Balance = wallet?.Balance ?? 0 };
    }

    public async Task<decimal> GetBalanceAsync(int userId) =>
        (await walletRepository.FirstOrDefaultAsync(x => x.UserId == userId))?.Balance ?? 0;

    public async Task<Result<RegisterChargeWalletDto>> CreateDepositRequestAsync(CreateWalletDepositViewModel model)
    {
        if (model is null || model.UserId is not > 0 || model.Amount <= 0 || model.Amount > MaxDeposit)
            return Result.Failure<RegisterChargeWalletDto>(ErrorMessages.BadRequestError);

        var gateway = await paymentGatewayRepository.FirstOrDefaultAsync(g => g.Id == model.GatewayId && g.IsActive && !g.IsDeleted);
        if (gateway is null) return Result.Failure<RegisterChargeWalletDto>(ErrorMessages.PaymentGatewayNotFound);

        var userId = model.UserId.Value;
        var wallet = await walletRepository.GetOrCreateAsync(userId);

        var transaction = new WalletTransaction
        {
            Wallet = wallet, UserId = userId, Type = WalletTransactionType.Deposit, Status = WalletTransactionStatus.Pending,
            Case = WalletTransactionCase.ChargeWallet, Price = model.Amount, BalanceBefore = wallet.Balance, BalanceAfter = wallet.Balance,
            TrackingCode = ShortLinkGenerators.GenerateBuyPlanTrackingCode(), ExpireTime = DateTime.Now.AddMinutes(30), IP = model.UserIP,
            Description = "شارژ کیف پول"
        };
        await walletTransactionRepository.InsertAsync(transaction);

        var request = new PaymentRequest
        {
            UserId = userId, Wallet = wallet, WalletTransaction = transaction, Price = model.Amount, WalletPaymentAmount = 0,
            Type = PaymentRequestType.Wallet, GatewayId = gateway.Id
        };
        await paymentRequestRepository.InsertAsync(request);
        await walletRepository.SaveChangesAsync();

        return new RegisterChargeWalletDto { UserId = userId, PaymentRequestId = request.Id };
    }

    #endregion

    // from/to arrive as Persian-calendar text from the filter inputs; an unreadable one is ignored
    private static void AddDates(string? from, string? to, FilterConditions<WalletTransaction> conditions)
    {
        if (TryParseDate(from, out var f)) conditions.Add(x => x.CreatedDate >= f);
        if (TryParseDate(to, out var t)) conditions.Add(x => x.CreatedDate < t.AddDays(1));
    }

    private static bool TryParseDate(string? text, out DateTime date)
    {
        date = default;
        return !string.IsNullOrWhiteSpace(text) && DateTime.TryParse(text, out date);
    }
}
