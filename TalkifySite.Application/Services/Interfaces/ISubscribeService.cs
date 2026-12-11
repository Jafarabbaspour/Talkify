

using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Subscribe;

namespace TalkifySite.Application.Services.Interfaces;

public interface ISubscribeService
{
    Task<Result<AdminFilterSubscriberViewModel>> FilterAsync(AdminFilterSubscriberViewModel filter);

    Task<Result> AddAsync(AddSubscriberViewModel model);

}