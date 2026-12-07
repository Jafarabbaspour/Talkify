using TaskjooSite.Application.Extensions;
using TaskjooSite.Application.Mappers.LicenseMappings;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Application.Statics;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Models.License;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Application.Services.Implementations;

public class LicenseService(ILicenseRepository licenseRepository) : ILicenseService
{
    public async Task<Result<AdminFilterLicenseViewModel>> FilterAsync(AdminFilterLicenseViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<License>();
        var orders = Filter.GenerateOrders<License>();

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

        await licenseRepository.FilterAsync(filter, conditions, x => x.MapToAdminLicenseViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(CreateLicenseViewModel model)
    {
        var license = model.MapToLicense();

        #region Add Image

        if (model.Image is not null)
        {
            var guidFileName = Guid.NewGuid().ToString();
            var result = await model.Image.AddImageToServer(FilePaths.LicenseImage, 384, 269, FilePaths.LicenseThumbImage, suggestedFileName: guidFileName);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            license.Image = result.Value;
        }
        #endregion
        
        await licenseRepository.InsertAsync(license);
        await licenseRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<UpdateLicenseViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<UpdateLicenseViewModel>(ErrorMessages.BadRequestError);

        var License = await licenseRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (License is null)
            return Result.Failure<UpdateLicenseViewModel>(ErrorMessages.NotFoundError);

        return License.MapToAdminUpdateLicenseViewModel();
    }

    public async Task<Result> UpdateAsync(UpdateLicenseViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var license = await licenseRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (license is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        license.UpdateLicense(model);
        
        
        if (model.ImageFile is not null)
        {
            var result = await model.ImageFile.AddImageToServer(FilePaths.LicenseImage,  384, 269, FilePaths.LicenseThumbImage, deleteFileName: license.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            license.Image = result.Value;
        }

        licenseRepository.Update(license);
        await licenseRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var license = await licenseRepository.GetByIdAsync(id);

        if (license is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = licenseRepository.SoftDeleteOrRecover(license);
        await licenseRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<List<LicenseViewModel>>> GetBySlugAsync(string slug)
    {
        throw new NotImplementedException();
    }
}