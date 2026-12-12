using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.User;

namespace TalkifySite.Domain.Contracts;

public interface IUserRepository : IEfRepository<User>
{
    /// <summary>Counts one try of this code; false when no tries are left. One statement, so parallel requests cannot pass it.</summary>
    Task<bool> TryUseCodeAttemptAsync(int userId, string code, int maxAttempts);

    /// <summary>Uses the code up; false when another request already did.</summary>
    Task<bool> TryConsumeCodeAsync(int userId, string code);

    /// <summary>Stores a new code only when no code is alive; false means another request just issued one.</summary>
    Task<bool> TryIssueCodeAsync(int userId, string code, DateTime expires);

    /// <summary>Lets a new code be asked for at once, after this one could not be sent.</summary>
    Task ExpireCodeAsync(int userId, string code);
}

