using TaskjooSite.Domain.Models.Subscribe;
using TaskjooSite.Domain.ViewModels.Subscribe;

namespace TaskjooSite.Application.Mappers.SubscribeMappings;

public static class SubscribeMapper
{
    #region Admin

    public static SubscriberViewModel MapToAdminSubscribeViewModel(this Subscribe model) =>
        new()
        {
            Id = model.Id,
            Email = model.Email,
        };

    public static Subscribe MapToAddSubscribe(this AddSubscriberViewModel model) =>
        new()
        {
            Email = model.Email,
        };

    #endregion
}