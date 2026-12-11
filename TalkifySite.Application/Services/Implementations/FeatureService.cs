using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.FeatureMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.About;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Implementations;

public class FeatureService(IFeatureRepository featureRepository) : IFeatureService
{
    public async Task<List<FeatureViewModel>> GetAllForSiteAsync()
    {
        var items = await featureRepository.GetAllAsync(x => !x.IsDeleted);
        return items.OrderBy(x => x.CreatedDate).Select(x => x.MapToClientFeatureViewModel()).ToList();
    }

    public async Task<Result<AdminFilterFeatureViewModel>> FilterAsync(AdminFilterFeatureViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<Feature>();
        var orders = Filter.GenerateOrders<Feature>();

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

        await featureRepository.FilterAsync(filter, conditions, x => x.MapToAdminFeatureViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(CreateFeatureViewModel model)
    {
        var feature = model.MapToFeature();

        
        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.FeatureImage,  384, 269, FilePaths.FeatureThumbImage, deleteFileName: feature.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            feature.Image = result.Value;
        }
        
        await featureRepository.InsertAsync(feature);
        await featureRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<UpdateFeatureViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<UpdateFeatureViewModel>(ErrorMessages.BadRequestError);

        var Feature = await featureRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (Feature is null)
            return Result.Failure<UpdateFeatureViewModel>(ErrorMessages.NotFoundError);

        return Feature.MapToAdminUpdateFeatureViewModel();
    }

    public async Task<Result> UpdateAsync(UpdateFeatureViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var feature = await featureRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (feature is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        feature.UpdateFeature(model);

        if (model.ImageFile is not null)
        {
            var result = await model.ImageFile.AddImageToServer(FilePaths.FeatureImage,  384, 269, FilePaths.FeatureThumbImage, deleteFileName: feature.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            feature.Image = result.Value;
        }
        
        featureRepository.Update(feature);
        await featureRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var Feature = await featureRepository.GetByIdAsync(id);

        if (Feature is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = featureRepository.SoftDeleteOrRecover(Feature);
        await featureRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }
}