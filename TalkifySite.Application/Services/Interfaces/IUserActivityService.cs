using TalkifySite.Domain.Models.UserActivities;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.UserActivity;

namespace TalkifySite.Application.Services.Interfaces;

public interface IUserActivityService
{
    Task InsertAsync(UserActivity activity);
    Task<Result<FilterUserActivityViewModel>> FilterAsync(FilterUserActivityViewModel filter);
    Task<Result<(UserActivity Activity, string? UserName)>> GetDetailAsync(string id);
}
