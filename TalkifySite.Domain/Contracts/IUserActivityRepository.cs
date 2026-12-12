using MongoDB.Bson;
using TalkifySite.Domain.Models.UserActivities;
using TalkifySite.Domain.ViewModels.UserActivity;

namespace TalkifySite.Domain.Contracts;

public interface IUserActivityRepository
{
    Task InsertAsync(UserActivity activity);
    Task FilterAsync(FilterUserActivityViewModel filter, int? userId, DateTime? from, DateTime? to);
    Task<UserActivity?> GetAsync(ObjectId id);

    /// <summary>Creates the indexes, including the one that drops old records by itself.</summary>
    Task EnsureIndexesAsync(TimeSpan keepFor);
}
