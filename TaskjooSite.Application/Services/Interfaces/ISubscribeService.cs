

using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Subscribe;

namespace TaskjooSite.Application.Services.Interfaces;

public interface ISubscribeService
{
    Task<Result<AdminFilterSubscriberViewModel>> FilterAsync(AdminFilterSubscriberViewModel filter);

    Task<Result> AddAsync(AddSubscriberViewModel model);

}