using MongoDB.Bson;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.UserActivities;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.UserActivity;

namespace TalkifySite.Application.Services.Implementations;

public class UserActivityService(IUserActivityRepository activities, IUserRepository users) : IUserActivityService
{
    public Task InsertAsync(UserActivity activity) => activities.InsertAsync(activity);

    public async Task<Result<FilterUserActivityViewModel>> FilterAsync(FilterUserActivityViewModel filter)
    {
        filter ??= new();

        int? userId = null;
        if (!string.IsNullOrWhiteSpace(filter.Mobile))
        {
            var mobile = filter.Mobile.Trim().ConvertToEnglishNumber();
            userId = (await users.FirstOrDefaultAsync(x => x.Mobile == mobile))?.Id ?? 0; // 0: nobody has it
        }

        DateTime? from = string.IsNullOrWhiteSpace(filter.FromDate) ? null : filter.FromDate.ToMiladiDateTime();
        DateTime? to = string.IsNullOrWhiteSpace(filter.ToDate) ? null : filter.ToDate.ToMiladiDateTime().Date.AddDays(1);

        await activities.FilterAsync(filter, userId, from, to);

        var names = await NamesAsync(filter.Entities.Where(x => x.UserId > 0).Select(x => x.UserId!.Value));
        foreach (var item in filter.Entities)
            item.UserName = item.UserId is { } id ? names.GetValueOrDefault(id) : null;

        return filter;
    }

    public async Task<Result<(UserActivity Activity, string? UserName)>> GetDetailAsync(string id)
    {
        if (!ObjectId.TryParse(id, out var key) || await activities.GetAsync(key) is not { } activity)
            return Result.Failure<(UserActivity, string?)>(ErrorMessages.NotFoundError);

        var names = await NamesAsync(activity.UserId is > 0 ? [activity.UserId.Value] : []);
        return (activity, activity.UserId is { } userId ? names.GetValueOrDefault(userId) : null);
    }

    private async Task<Dictionary<int, string>> NamesAsync(IEnumerable<int> ids)
    {
        var wanted = ids.Distinct().ToList();
        if (wanted.Count == 0) return [];

        return (await users.GetAllAsync(x => wanted.Contains(x.Id)))
            .ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName} {x.Mobile}".Trim());
    }
}
