using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.WhyUsMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.About;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Implementations;

public class WhyUsService(IWhyUsRepository whyUsRepository) : IWhyUsService
{
    public async Task<List<WhyUsViewModel>> GetAllForSiteAsync()
    {
        var items = await whyUsRepository.GetAllAsync(x => !x.IsDeleted);
        return items.OrderBy(x => x.CreatedDate).Select(x => x.MapToClientWhyUsViewModel()).ToList();
    }

    public async Task<Result<AdminFilterWhyUsViewModel>> FilterAsync(AdminFilterWhyUsViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<WhyUs>();
        var orders = Filter.GenerateOrders<WhyUs>();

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

        await whyUsRepository.FilterAsync(filter, conditions, x => x.MapToAdminWhyUsViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(CreateWhyUsViewModel model)
    {
        var whyUs = model.MapToWhyUs();

        
        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.WhyUsImage,  384, 269, FilePaths.WhyUsThumbImage, deleteFileName: whyUs.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            whyUs.Image = result.Value;
        }
        
        await whyUsRepository.InsertAsync(whyUs);
        await whyUsRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<UpdateWhyUsViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<UpdateWhyUsViewModel>(ErrorMessages.BadRequestError);

        var WhyUs = await whyUsRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (WhyUs is null)
            return Result.Failure<UpdateWhyUsViewModel>(ErrorMessages.NotFoundError);

        return WhyUs.MapToAdminUpdateWhyUsViewModel();
    }

    public async Task<Result> UpdateAsync(UpdateWhyUsViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var whyUs = await whyUsRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (whyUs is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        whyUs.UpdateWhyUs(model);

        if (model.ImageFile is not null)
        {
            var result = await model.ImageFile.AddImageToServer(FilePaths.WhyUsImage,  384, 269, FilePaths.WhyUsThumbImage, deleteFileName: whyUs.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            whyUs.Image = result.Value;
        }
        
        whyUsRepository.Update(whyUs);
        await whyUsRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var WhyUs = await whyUsRepository.GetByIdAsync(id);

        if (WhyUs is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = whyUsRepository.SoftDeleteOrRecover(WhyUs);
        await whyUsRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<List<WhyUsViewModel>>> GetBySlugAsync(string slug)
    {
        throw new NotImplementedException();
    }
}