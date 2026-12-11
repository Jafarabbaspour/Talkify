using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Mappers.SmsProvider;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.SmsProvider;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.SmsProvider;

namespace TalkifySite.Application.Services.Implementations;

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