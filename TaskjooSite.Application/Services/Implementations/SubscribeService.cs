using TaskjooSite.Application.Mappers.SubscribeMappings;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Models.Subscribe;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Subscribe;

namespace TaskjooSite.Application.Services.Implementations;

public class SubscribeService(ISubscribeRepository subscribeRepository) : ISubscribeService
{
    public async Task<Result<AdminFilterSubscriberViewModel>> FilterAsync(AdminFilterSubscriberViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<Subscribe>();
        var orders = Filter.GenerateOrders<Subscribe>();

        #region Filter

        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted:
                conditions.Add(x => !x.IsDeleted);
                break;
            case DeleteStatus.All:
                break;
            case DeleteStatus.Deleted:
                conditions.Add(x => x.IsDeleted);
                break;
        }

        switch (filter.FilterOrderBy)
        {
            case FilterOrderBy.Descending:
                orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);
                break;

            case FilterOrderBy.Ascending:
                orders.Add(x => x.CreatedDate);
                break;
        }

        #endregion

        await subscribeRepository.FilterAsync(filter, conditions, x => x.MapToAdminSubscribeViewModel(), orders);
        return filter;
    }


    public async Task<Result> AddAsync(AddSubscriberViewModel model)
    {
        var faq = model.MapToAddSubscribe();

        await subscribeRepository.InsertAsync(faq);
        await subscribeRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
        
    }
    
}