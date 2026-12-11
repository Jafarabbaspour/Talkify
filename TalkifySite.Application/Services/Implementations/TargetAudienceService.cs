using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.TargetAudienceMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.TargetAudience;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Implementations;

public class TargetAudienceService(ITargetAudienceRepository targetAudienceRepository) : ITargetAudienceService
{
    public async Task<List<TargetAudienceViewModel>> GetAllForSiteAsync()
    {
        var items = await targetAudienceRepository.GetAllAsync(x => !x.IsDeleted);
        return items.OrderBy(x => x.CreatedDate).Select(x => x.MapToClientTargetAudienceViewModel()).ToList();
    }

    public async Task<Result<AdminFilterTargetAudienceViewModel>> FilterAsync(AdminFilterTargetAudienceViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<TargetAudience>();
        var orders = Filter.GenerateOrders<TargetAudience>();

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

        await targetAudienceRepository.FilterAsync(filter, conditions, x => x.MapToAdminTargetAudienceViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(CreateTargetAudienceViewModel model)
    {
        var targetAudience = model.MapToTargetAudience();

        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.TargetAudienceImage,  384, 269, FilePaths.TargetAudienceThumbImage, deleteFileName: targetAudience.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            targetAudience.Image = result.Value;
        }
        await targetAudienceRepository.InsertAsync(targetAudience);
        await targetAudienceRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<UpdateTargetAudienceViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<UpdateTargetAudienceViewModel>(ErrorMessages.BadRequestError);

        var TargetAudience = await targetAudienceRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (TargetAudience is null)
            return Result.Failure<UpdateTargetAudienceViewModel>(ErrorMessages.NotFoundError);

        return TargetAudience.MapToAdminUpdateTargetAudienceViewModel();
    }

    public async Task<Result> UpdateAsync(UpdateTargetAudienceViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var targetAudience = await targetAudienceRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (targetAudience is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        targetAudience.UpdateTargetAudience(model);

        if (model.ImageFile is not null)
        {
            var result = await model.ImageFile.AddImageToServer(FilePaths.TargetAudienceImage,  384, 269, FilePaths.TargetAudienceThumbImage, deleteFileName: targetAudience.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            targetAudience.Image = result.Value;
        }
        targetAudienceRepository.Update(targetAudience);
        await targetAudienceRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var TargetAudience = await targetAudienceRepository.GetByIdAsync(id);

        if (TargetAudience is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = targetAudienceRepository.SoftDeleteOrRecover(TargetAudience);
        await targetAudienceRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<List<TargetAudienceViewModel>>> GetBySlugAsync(string slug)
    {
        throw new NotImplementedException();
    }
}