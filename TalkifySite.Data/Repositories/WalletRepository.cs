using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Wallet;

namespace TalkifySite.Data.Repositories;

public class WalletRepository(TalkifySiteDbContext context) : EfRepository<Wallet, int>(context), IWalletRepository
{
    public async Task<bool> TryDebitAsync(int walletId, decimal amount) =>
        await DbSet.Where(w => w.Id == walletId && w.Balance >= amount)
            .ExecuteUpdateAsync(s => s.SetProperty(w => w.Balance, w => w.Balance - amount)) > 0;

    public async Task CreditAsync(int walletId, decimal amount) =>
        await DbSet.Where(w => w.Id == walletId)
            .ExecuteUpdateAsync(s => s.SetProperty(w => w.Balance, w => w.Balance + amount));

    public async Task<decimal> GetBalanceAsync(int walletId) =>
        await DbSet.AsNoTracking().Where(w => w.Id == walletId).Select(w => w.Balance).FirstOrDefaultAsync();

    public async Task<Wallet> GetOrCreateAsync(int userId)
    {
        var wallet = await DbSet.FirstOrDefaultAsync(w => w.UserId == userId);
        if (wallet is not null) return wallet;

        wallet = new Wallet { UserId = userId };
        await DbSet.AddAsync(wallet);
        try
        {
            await Context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // two requests created it at once: the unique index let one in, so the other one reads it
            Context.Entry(wallet).State = EntityState.Detached;
            wallet = await DbSet.FirstAsync(w => w.UserId == userId);
        }
        return wallet;
    }
}
