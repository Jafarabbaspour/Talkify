using Microsoft.EntityFrameworkCore;
using TaskjooSite.Application.Extensions;
using TaskjooSite.Application.Mappers.PaymentGateway;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Application.Statics;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Models.PaymentGateway;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.PaymentGateway;
using TopLearn.Domain.Contracts;


namespace TaskjooSite.Application.Services.Implementations;

public class PaymentGatewayService(IPaymentGatewayRepository paymentGatewayRepository) : IPaymentGatewayService
{
    public async Task<AdminSideFilterPaymentGatewayViewModel> AdminFilterAsync(AdminSideFilterPaymentGatewayViewModel filter)
    {
        filter ??= new();

        var order = Filter.GenerateOrders<PaymentGateway>();
        var conditions = Filter.GenerateConditions<PaymentGateway>();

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

        await paymentGatewayRepository.FilterAsync(filter, conditions, s => s.ToAdminSidePaymentGatewayViewModel(),
            order);
        return filter;
    }

    public async Task<Result> CreateGatewayAsync(AdminSideCreatePaymentGatewayViewModel model)
    {
        if (await paymentGatewayRepository.AnyAsync(s => s.GatewayType == model.GatewayType))
            return Result.Failure(string.Format(ErrorMessages.AlreadyExistError, "نوع درگاه"));

        var gateway = model.ToPaymentGateway();

        #region Set Default

        if (!await paymentGatewayRepository.AnyAsync(s => s.IsDefault))
            gateway.IsDefault = true;

        #endregion

        #region Upload Image

        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.PaymentGatewayPath,  384, 269, FilePaths.PaymentGatewayPath, deleteFileName: gateway.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            gateway.Image = result.Value;
        }
        #endregion

        await paymentGatewayRepository.InsertAsync(gateway);
        await paymentGatewayRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<AdminSideUpdatePaymentGatewayViewModel>> FillModelForEditAsync(short id)
    {
        if (id < 1) return Result.Failure<AdminSideUpdatePaymentGatewayViewModel>(ErrorMessages.BadRequestError);

        var modelFromDatabase = await paymentGatewayRepository.GetByIdAsync(id);

        if (modelFromDatabase is null)
            return Result.Failure<AdminSideUpdatePaymentGatewayViewModel>(ErrorMessages.NotFoundError);

        return modelFromDatabase.ToAdminSideUpdatePaymentGatewayViewModel();
    }

    public async Task<Result> UpdateGatewayAsync(AdminSideUpdatePaymentGatewayViewModel model)
    {
        if (model.Id < 1) return Result.Failure(ErrorMessages.BadRequestError);

        var modelFromDatabase = await paymentGatewayRepository.GetByIdAsync(model.Id);

        if (modelFromDatabase is null) return Result.Failure(ErrorMessages.NotFoundError);

        model.UpdatePaymentGateWay(modelFromDatabase);

        #region Upload Image

        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(
                FilePaths.PaymentGatewayPath,  384, 269, FilePaths.PaymentGatewayPath, deleteFileName: model.ImageName);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            model.ImageName = result.Value;
        }
        #endregion



        paymentGatewayRepository.Update(modelFromDatabase);
        await paymentGatewayRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverGatewayAsync(short id)
    {
        if (id < 1) return Result.Failure(ErrorMessages.BadRequestError);

        var modelFromDatabase = await paymentGatewayRepository.GetByIdAsync(id);

        if (modelFromDatabase is null) return Result.Failure(ErrorMessages.NotFoundError);

        paymentGatewayRepository.SoftDeleteOrRecover(modelFromDatabase);
        modelFromDatabase.IsDefault = false;
        await paymentGatewayRepository.SaveChangesAsync();

        #region Check if There is no IsDefault

        if (!await paymentGatewayRepository.AnyAsync(s => s.IsDefault && !s.IsDeleted && s.Id != id))
        {
            var gateway = await paymentGatewayRepository.FirstOrDefaultAsync(s => !s.IsDeleted);
            if (gateway is not null)
                gateway.IsDefault = true;
        }

        await paymentGatewayRepository.SaveChangesAsync();

        #endregion

        return Result.Success();
    }

    public async Task<Result> MarkGatewayAsDefault(short id)
    {
        if (id < 1) return Result.Failure(ErrorMessages.BadRequestError);

        var modelFromDatabase = await paymentGatewayRepository.GetByIdAsync(id);

        if (modelFromDatabase is null) return Result.Failure(ErrorMessages.NotFoundError);

        await paymentGatewayRepository.ExecuteUpdateAsync(setPropertyCalls: s =>
            s.SetProperty(a => a.IsDefault, false));

        modelFromDatabase.IsDefault = true;
        paymentGatewayRepository.Update(modelFromDatabase);
        await paymentGatewayRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.SuccessfullyDone);
    }
}