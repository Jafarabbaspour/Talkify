using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.ElectronicSymbol;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.ElectronicSymbol;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.ElectronicSymbol;



namespace TalkifySite.Application.Services.Implementations;

public class ElectronicSymbolService(IElectronicSymbolRepository electronicSymbolRepository) : IElectronicSymbolService
{
    public async Task<List<AdminSideElectronicSymbolViewModel>> GetAllForSiteAsync()
    {
        var items = await electronicSymbolRepository.GetAllAsync(x => !x.IsDeleted);
        return items.OrderBy(x => x.Order).Select(x => x.ToAdminSideElectronicSymbolViewModel()).ToList();
    }

    public async Task<AdminSideFilterElectronicSymbolViewModel> AdminSideFilterAsync(AdminSideFilterElectronicSymbolViewModel filter)
    {
        filter ??= new();

        var order = Filter.GenerateOrders<ElectronicSymbol>();

        var conditions = Filter.GenerateConditions<ElectronicSymbol>();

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

        await electronicSymbolRepository.FilterAsync(filter, conditions, s => s.ToAdminSideElectronicSymbolViewModel(),
            order);
        return filter;
    }

    public async Task<Result> CreateSymbolAsync(AdminSideCreateElectronicSymbolViewModel model)
    {
        var electronicSymbol = model.ToElectronicSymbol();

        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.ElectronicSymbolImage,  384, 269, FilePaths.ElectronicSymbolThumbImage);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            electronicSymbol.Image = result.Value;
        }
        
        await electronicSymbolRepository.InsertAsync(electronicSymbol);
        await electronicSymbolRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<AdminSideUpdateElectronicSymbolViewModel>> FillModelForEditAsync(short id)
    {
        if (id < 1) return Result.Failure<AdminSideUpdateElectronicSymbolViewModel>(ErrorMessages.BadRequestError);

        var modelFromDatabase = await electronicSymbolRepository.GetByIdAsync(id);

        if (modelFromDatabase is null)
            return Result.Failure<AdminSideUpdateElectronicSymbolViewModel>(ErrorMessages.NotFoundError);

        return modelFromDatabase.ToAdminSideUpdateElectronicSymbolViewModel();
    }

    public async Task<Result> UpdateSymbolAsync(AdminSideUpdateElectronicSymbolViewModel model)
    {
        if (model.Id < 1) return Result.Failure(ErrorMessages.BadRequestError);

        var modelFromDatabase = await electronicSymbolRepository.GetByIdAsync(model.Id);

        if (modelFromDatabase is null) return Result.Failure(ErrorMessages.NotFoundError);

        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.ElectronicSymbolImage,  384, 269, FilePaths.ElectronicSymbolThumbImage, deleteFileName: model.ImageName);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            model.ImageName = result.Value;
        }
        
        model.UpdateElectronicSymbol(modelFromDatabase);

        electronicSymbolRepository.Update(modelFromDatabase);
        await electronicSymbolRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverSymbolAsync(short id)
    {
        if (id < 1) return Result.Failure(ErrorMessages.BadRequestError);

        var modelFromDatabase = await electronicSymbolRepository.GetByIdAsync(id);

        if (modelFromDatabase is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        electronicSymbolRepository.SoftDeleteOrRecover(modelFromDatabase);
        await electronicSymbolRepository.SaveChangesAsync();

        return Result.Success();
    }
}