using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Wallet;

namespace TalkifySite.Domain.Contracts;

public interface IWalletRepository : IEfRepository<Wallet>
{
    /// <summary>Takes money out in one UPDATE that only succeeds while the balance covers it, so two purchases can never spend the same money twice.</summary>
    Task<bool> TryDebitAsync(int walletId, decimal amount);

    /// <summary>Puts money back (a refund when something after a debit fails).</summary>
    Task CreditAsync(int walletId, decimal amount);

    /// <summary>The balance as the database holds it now (never a tracked, stale copy).</summary>
    Task<decimal> GetBalanceAsync(int walletId);

    /// <summary>The wallet of a user, created on first use.</summary>
    Task<Wallet> GetOrCreateAsync(int userId);
}
