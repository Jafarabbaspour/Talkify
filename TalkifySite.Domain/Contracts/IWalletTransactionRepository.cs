using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Wallet;

namespace TalkifySite.Domain.Contracts;

public interface IWalletTransactionRepository:IEfRepository<WalletTransaction>
{
    /// <summary>The status as it is stored now, past anything this request already loaded.</summary>
    Task<TalkifySite.Domain.Enums.Wallet.WalletTransactionStatus> GetStatusAsync(int transactionId);
}