using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Wallet;

namespace TalkifySite.Domain.Contracts;

public interface IWalletTransactionRepository:IEfRepository<WalletTransaction>;