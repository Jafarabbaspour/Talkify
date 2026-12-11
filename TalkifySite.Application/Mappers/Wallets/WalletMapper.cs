using System.Linq.Expressions;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.Extensions;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.ViewModels.Wallet;

namespace TalkifySite.Application.Mappers.Wallets;

public static class WalletMapper
{
    public static Expression<Func<Wallet, WalletViewModel>> MapToWalletViewModel =>
        wallet => new()
        {
            Id = wallet.Id,
            Balance = wallet.Balance
        };

    public static Expression<Func<WalletTransaction, WalletTransactionListViewModel>>
        MapToWalletTransactionListViewModel => transaction => new()
        {
            Id = transaction.Id,
            Type = transaction.Type,
            Status = transaction.Status,
            Price = transaction.Price,
            BalanceBefore = transaction.BalanceBefore,
            BalanceAfter = transaction.BalanceAfter,
            TrackingCode = transaction.TrackingCode,
            Description = transaction.Description,
            CreatedDate = transaction.CreatedDate
        };

    public static Expression<Func<WalletTransaction, WalletTransactionDetailViewModel>>
        MapToWalletTransactionDetailViewModel => transaction => new()
        {
            Id = transaction.Id,
            Type = transaction.Type,
            Status = transaction.Status,
            Price = transaction.Price,
            BalanceBefore = transaction.BalanceBefore,
            BalanceAfter = transaction.BalanceAfter,
            TrackingCode = transaction.TrackingCode,
            Description = transaction.Description,
            ExpireTime = transaction.ExpireTime,
            CreatedDate = transaction.CreatedDate
        };

    public static WalletTransaction MapToWalletTransaction(
        this AdminCreateWalletTransactionViewModel model,
        Wallet wallet,
        string trackingCode)
    {
        return new WalletTransaction
        {
            Wallet = wallet,
            UserId = model.UserId,
            AdminUserId = model.AdminUserId,
            Type = model.Type,
            Status = WalletTransactionStatus.Successful,
            Price = model.Price,
            TrackingCode = trackingCode,
            Description = model.Description,
            IP = model.IP
        };
    }
    
    public static Expression<Func<WalletTransaction, AdminWalletTransactionViewModel>>
        MapToAdminWalletTransactionViewModel =>
        transaction => new AdminWalletTransactionViewModel
        {
            Id = transaction.Id,
            Type = transaction.Type,
            Status = transaction.Status,
            Price = transaction.Price,
            TrackingCode = transaction.TrackingCode,
            UserFullName = transaction.User != null
                ? transaction.User.GetUserDisplayName()
                : null,
            CreatedDate = transaction.CreatedDate
        };
}