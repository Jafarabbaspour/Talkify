using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Wallet;

namespace TalkifySite.Data.Repositories;

public class WalletTransactionRepository(TalkifySiteDbContext context)
    : EfRepository<WalletTransaction, int>(context), IWalletTransactionRepository
{
    public Task<TalkifySite.Domain.Enums.Wallet.WalletTransactionStatus> GetStatusAsync(int transactionId) =>
        DbSet.Where(x => x.Id == transactionId).Select(x => x.Status).SingleAsync();
}