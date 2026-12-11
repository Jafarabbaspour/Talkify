using TalkifySite.Application.Extensions;
using GemShell.Domain.Enums.SmsProvider;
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
            conditions.Add(s => (EF.Functions.Like(s.Title, SearchText.Latin(filter.Title)) || EF.Functions.Like(s.Title, SearchText.Persian(filter.Title))));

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

        // without an active panel no login code can be sent
        if (modelFromDatabase.IsDefault && !model.IsDefault)
            return Result.Failure("برای غیرفعال کردن این پنل، پنل دیگری را فعال کنید.");

        if (modelFromDatabase.SmsProviderType == SmsProviderType.MeliPayamak)
        {
            if (model.IsDefault &&
                (string.IsNullOrWhiteSpace(model.UserName) || string.IsNullOrWhiteSpace(model.SenderNumber)))
                return Result.Failure("برای فعال کردن ملی پیامک، نام کاربری و شماره خط ارسال لازم است.");

            if (!string.IsNullOrWhiteSpace(model.OtpTemplate) && !int.TryParse(model.OtpTemplate.Trim(), out _))
                return Result.Failure("کد الگوی ملی پیامک (bodyId) باید عدد باشد.");
        }

        model.ToSmsProvider(modelFromDatabase);

        providerRepository.Update(modelFromDatabase);

        if (modelFromDatabase.IsDefault)
        {
            foreach (var other in await providerRepository.GetAllAsync(s => s.IsDefault && s.Id != model.Id))
            {
                other.IsDefault = false;
                providerRepository.Update(other);
            }
        }

        await providerRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }
}