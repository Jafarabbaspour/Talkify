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

    public async Task<bool> TryIssueCodeAsync(int userId, string code, DateTime expires)
    {
        var now = DateTime.Now;
        return await DbSet
            .Where(x => x.Id == userId && (x.ActiveCode == null || x.ActiveCode == "" ||
                                           x.ActiveCodeExpireTime == null || x.ActiveCodeExpireTime <= now))
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.ActiveCode, code)
                .SetProperty(x => x.ActiveCodeExpireTime, expires)
                .SetProperty(x => x.ActiveCodeAttempts, 0)) == 1;
    }

    public Task ExpireCodeAsync(int userId, string code) =>
        DbSet.Where(x => x.Id == userId && x.ActiveCode == code)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ActiveCodeExpireTime, DateTime.Now));

    public async Task<bool> TryConsumeCodeAsync(int userId, string code) =>
        await DbSet
            .Where(x => x.Id == userId && x.ActiveCode == code)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.ActiveCode, (string?)null)
                .SetProperty(x => x.ActiveCodeExpireTime, (DateTime?)null)
                .SetProperty(x => x.ActiveCodeAttempts, 0)) == 1;
}