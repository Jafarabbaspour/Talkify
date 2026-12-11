using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.User;

namespace TalkifySite.Domain.Contracts;

public interface IUserRepository : IEfRepository<User>
{
    /// <summary>Counts one try of this code; false when no tries are left. One statement, so parallel requests cannot pass it.</summary>
    Task<bool> TryUseCodeAttemptAsync(int userId, string code, int maxAttempts);

    /// <summary>Uses the code up; false when another request already did.</summary>
    Task<bool> TryConsumeCodeAsync(int userId, string code);
}

