using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.SocialMediaMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Data.Repositories;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.SocialMedia;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.SocialNetwork;
using TalkifySite.Domain.ViewModels.Client.SocialNetwork;

namespace TalkifySite.Application.Services.Implementations;

public class SocialMediaService(ISocialMediaRepository socialMediaRepository):ISocialMediaService
{
    #region Filter

    public async Task<AdminFilterSocialMediaViewModel> FilterAsync(AdminFilterSocialMediaViewModel filter)
    {
        filter = filter ?? new AdminFilterSocialMediaViewModel();

        var condition = Filter.GenerateConditions<SocialMedia>();
        var order = Filter.GenerateOrders<SocialMedia>();

        #region Filter

        if (!string.IsNullOrEmpty(filter.Title))
            condition.Add(u => EF.Functions.Like(u.Title, $"%{filter.Title}%"));


        switch (filter.FilterOrderBy)
        {
            case FilterOrderBy.Ascending:
                order.Add(u => u.CreatedDate);
                break;
            case FilterOrderBy.Descending:
                break;
        }

        #endregion

        await socialMediaRepository.FilterAsync(filter, condition, u => u.MapToSocialMediaViewModel(), order);
        return filter;
    }

    #endregion

    #region Create

    public async Task<Result> CreateAsync(AdminCreateSocialMediaViewModel model)
    {
        if (await socialMediaRepository.AnyAsync(u => u.Title.ToLower().Trim() == model.Title.ToLower().Trim()))
        {
            return Result.Failure(string.Format(ErrorMessages.AlreadyExistError, model.Title));
        }

        var res = model.Icon.IsSvg();
        if (!res)
            return Result.Failure(ErrorMessages.FileFormatError);

        var iconName = await model.Icon.AddImageToServer(FilePaths.SocialMediaImage, checkImageFormat: false);

        model.IconName = iconName.Value;

        await socialMediaRepository.InsertAsync(model.MapToSocialMedia());

        await socialMediaRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    #endregion

    #region FillModelForUpdate

    public async Task<Result<AdminSocialMediaUpdateViewModel>> FillModelForUpdateAsync(byte id)
    {
        if (id < 1)
            return Result.Failure<AdminSocialMediaUpdateViewModel>(ErrorMessages.BadRequestError);

        var SocialMedia = await socialMediaRepository.GetByIdAsync(id);

        if (SocialMedia is null)
            return Result.Failure<AdminSocialMediaUpdateViewModel>(ErrorMessages.NotFoundError);

        return SocialMedia.MapToAdminSocialMediaUpdateViewModel();
    }

    #endregion

    #region UpdateAsync

    public async Task<Result> UpdateAsync(AdminSocialMediaUpdateViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        
        var SocialMedia = await socialMediaRepository.GetByIdAsync(model.Id);
        
        if (SocialMedia is null)
            return Result.Failure(ErrorMessages.NotFoundError);
        
        if (SocialMedia.Title.ToLower().Trim() != model.Title.ToLower().Trim())
        {
            if (await socialMediaRepository.AnyAsync(s => s.Title.ToLower().Trim() == model.Title.ToLower().Trim()))
                return Result.Failure(string.Format(ErrorMessages.ConflictError, model.Title));
        }

        
        if (model.Icon != null && model.Icon.IsSvg())
        {
            SocialMedia.IconName.DeleteImage(FilePaths.SocialMediaImage);
            var imageName = await model.Icon.AddImageToServer(FilePaths.SocialMediaImage, checkImageFormat: false);
            model.IconName = imageName.Value;
        }

        SocialMedia.MapToSocialMedia(model);
        socialMediaRepository.Update(SocialMedia);
        await socialMediaRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    #endregion

    #region Delete

    public async Task<Result> DeleteAsync(byte id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var SocialMedia = await socialMediaRepository.GetByIdAsync(id);

        if (SocialMedia is null)
            return Result.Failure(ErrorMessages.NotFoundError);
        SocialMedia.IconName.DeleteImage(FilePaths.SocialMediaImage);

        socialMediaRepository.Delete(SocialMedia);
        await socialMediaRepository.SaveChangesAsync();


        return Result.Success(SuccessMessages.DeleteSuccess);
    }

    #endregion

    #region GetAllAsync

    public async Task<Result<List<ClientSocialMediaViewModel>>> GetAllAsync()
    {
        var socialMedias = await socialMediaRepository.GetAllAsync(s => s.MapToClientSocialMediaViewModel());
        return socialMedias;
    }

    #endregion
}