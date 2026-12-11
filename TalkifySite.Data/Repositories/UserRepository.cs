using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.User;
using TalkifySite.Data.Repositories.Generics;

namespace TalkifySite.Data.Repositories;

public class UserRepository(TalkifySiteDbContext context) : EfRepository<User>(context), IUserRepository
{
    public async Task<bool> TryUseCodeAttemptAsync(int userId, string code, int maxAttempts) =>
        await DbSet
            .Where(x => x.Id == userId && x.ActiveCode == code && x.ActiveCodeAttempts < maxAttempts)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ActiveCodeAttempts, x => x.ActiveCodeAttempts + 1)) == 1;

    public async Task<bool> TryConsumeCodeAsync(int userId, string code) =>
        await DbSet
            .Where(x => x.Id == userId && x.ActiveCode == code)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.ActiveCode, (string?)null)
                .SetProperty(x => x.ActiveCodeExpireTime, (DateTime?)null)
                .SetProperty(x => x.ActiveCodeAttempts, 0)) == 1;
}