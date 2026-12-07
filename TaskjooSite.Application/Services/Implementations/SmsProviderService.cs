using Microsoft.EntityFrameworkCore;
using TaskjooSite.Application.Mappers.SmsProvider;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Models.SmsProvider;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.SmsProvider;

namespace TaskjooSite.Application.Services.Implementations;

public class SmsProviderService(ISmsProviderRepository providerRepository) : ISmsProviderService
{
   
    
    public async Task<AdminFilterSmsProviderViewModel> FilterAsync(AdminFilterSmsProviderViewModel filter)
    {
        
        filter ??= new();

        var order = Filter.GenerateOrders<SmsProvider>();

        var conditions = Filter.GenerateConditions<SmsProvider>();

        #region Filter

        if (!string.IsNullOrEmpty(filter.Title))
            conditions.Add(s => EF.Functions.Like(s.Title, $"%{filter.Title.Trim()}%"));

        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted:
                conditions.Add(s => !s.IsDeleted);
                break;
            case DeleteStatus.All:
                break;
            case DeleteStatus.Deleted:
                conditions.Add(s => s.IsDeleted);
                break;
        }

        #endregion

        await providerRepository.FilterAsync(filter, conditions, s => s.ToAdminSideSmsProviderViewModel(),
            order);
        return filter;
       
    }

    public async Task<Result<AdminSideUpdateSmsProviderViewModel>> FillModelForEditAsync(byte id)
    {
        if (id < 1) return Result.Failure<AdminSideUpdateSmsProviderViewModel>(ErrorMessages.BadRequestError);

        var modelFromDatabase = await providerRepository.GetByIdAsync(id);

        if (modelFromDatabase is null)
            return Result.Failure<AdminSideUpdateSmsProviderViewModel>(ErrorMessages.NotFoundError);

        return modelFromDatabase.ToAdminSideUpdateSmsProviderViewModel();
    }

    public async Task<Result> UpdateProviderAsync(AdminSideUpdateSmsProviderViewModel model)
    {
        if (model.Id < 1) return Result.Failure(ErrorMessages.BadRequestError);

        var modelFromDatabase = await providerRepository.GetByIdAsync(model.Id);

        if (modelFromDatabase is null) return Result.Failure(ErrorMessages.BadRequestError);

        model.ToSmsProvider(modelFromDatabase);

        providerRepository.Update(modelFromDatabase);
        await providerRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }
}