using MongoDB.Bson;
using MongoDB.Driver;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.UserActivities;
using TalkifySite.Domain.ViewModels.UserActivity;

namespace TalkifySite.Data.Repositories;

public class UserActivityRepository(TalkifySiteMongoDbContext context, IMongoDatabase database) : IUserActivityRepository
{
    public async Task InsertAsync(UserActivity activity)
    {
        context.UserActivities.Add(activity);
        await context.SaveChangesAsync();
    }

    public async Task FilterAsync(FilterUserActivityViewModel filter, int? userId, DateTime? from, DateTime? to)
    {
        IQueryable<UserActivity> query = context.UserActivities.AsNoTracking();

        if (userId is not null) query = query.Where(x => x.UserId == userId);
        if (!string.IsNullOrWhiteSpace(filter.Description)) query = query.Where(x => x.Description!.Contains(filter.Description.Trim()));
        if (!string.IsNullOrWhiteSpace(filter.Url)) query = query.Where(x => x.Url!.Contains(filter.Url.Trim()));
        if (!string.IsNullOrWhiteSpace(filter.IpAddress)) query = query.Where(x => x.IpAddress!.Contains(filter.IpAddress.Trim()));
        if (!string.IsNullOrWhiteSpace(filter.BrowserName)) query = query.Where(x => x.BrowserName!.Contains(filter.BrowserName.Trim()));
        if (from is not null) query = query.Where(x => x.CreatedDate >= from);
        if (to is not null) query = query.Where(x => x.CreatedDate < to);

        await filter.Paging(query.OrderByDescending(x => x.CreatedDate).Select(x => new UserActivityViewModel
        {
            Id = x.Id.ToString(),
            CreatedDate = x.CreatedDate,
            Description = x.Description,
            UserId = x.UserId,
            IpAddress = x.IpAddress,
            Method = x.Method,
            StatusCode = x.StatusCode,
            IsBot = x.IsBot,
            BotName = x.BotName
        }));
    }

    public Task<UserActivity?> GetAsync(ObjectId id) =>
        context.UserActivities.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task EnsureIndexesAsync(TimeSpan keepFor)
    {
        var keys = Builders<UserActivity>.IndexKeys;
        await database.GetCollection<UserActivity>("UserActivities").Indexes.CreateManyAsync(
        [
            new CreateIndexModel<UserActivity>(keys.Ascending(x => x.CreatedDate), new CreateIndexOptions { ExpireAfter = keepFor }),
            new CreateIndexModel<UserActivity>(keys.Ascending(x => x.UserId).Descending(x => x.CreatedDate))
        ]);
    }
}
