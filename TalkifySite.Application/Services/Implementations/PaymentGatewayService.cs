using TalkifySite.Application.Cache;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.PaymentGateway;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.PaymentGateway;
using TalkifySite.Domain.Models.PaymentGateway;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentGateway;
using TopLearn.Domain.Contracts;


namespace TalkifySite.Application.Services.Implementations;

public class PaymentGatewayService(IPaymentGatewayRepository paymentGatewayRepository) : IPaymentGatewayService
{
    private const string DefaultIsRequiredError = "همیشه باید یک درگاه پیش فرض باشد. ابتدا درگاه دیگری را پیش فرض کنید.";

    public async Task<AdminSideFilterPaymentGatewayViewModel> AdminFilterAsync(
        AdminSideFilterPaymentGatewayViewModel filter)
    {
        filter ??= new();

        var order = Filter.GenerateOrders<PaymentGateway>();
        var conditions = Filter.GenerateConditions<PaymentGateway>();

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

        // there is always a default: the first gateway becomes it, whatever was picked
        var status = await paymentGatewayRepository.AnyAsync(s => s.IsDefault)
            ? model.GatewayStatus
            : GatewayStatus.Default;

        #endregion

        #region Upload Image

        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.PaymentGatewayPath, 384, 269,
                FilePaths.PaymentGatewayPath, deleteFileName: gateway.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            gateway.Image = result.Value;
        }

        #endregion

        await ApplyStatusAsync(gateway, status);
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

        if (modelFromDatabase.IsDefault && model.GatewayStatus != GatewayStatus.Default)
            return Result.Failure(DefaultIsRequiredError);

        // the stored name, never the posted one: it picks the file to delete and is saved back
        model.ImageName = modelFromDatabase.Image;

        model.UpdatePaymentGateWay(modelFromDatabase);
        await ApplyStatusAsync(modelFromDatabase, model.GatewayStatus);

        #region Upload Image

        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(
                FilePaths.PaymentGatewayPath, 384, 269, FilePaths.PaymentGatewayPath, deleteFileName: model.ImageName);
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
        modelFromDatabase.IsBackup = false;
        await paymentGatewayRepository.SaveChangesAsync();

        #region Check if There is no IsDefault

        if (!await paymentGatewayRepository.AnyAsync(s => s.IsDefault && !s.IsDeleted && s.Id != id))
        {
            var gateway = await paymentGatewayRepository.FirstOrDefaultAsync(s => !s.IsDeleted && s.IsBackup)
                          ?? await paymentGatewayRepository.FirstOrDefaultAsync(s => !s.IsDeleted);
            if (gateway is not null)
                await ApplyStatusAsync(gateway, GatewayStatus.Default);
        }

        await paymentGatewayRepository.SaveChangesAsync();

        #endregion

        return Result.Success();
    }

    public Task<Result> MarkGatewayAsDefault(short id) => MarkGatewayAsync(id, GatewayStatus.Default);

    public Task<Result> MarkGatewayAsBackup(short id) => MarkGatewayAsync(id, GatewayStatus.Backup);

    private async Task<Result> MarkGatewayAsync(short id, GatewayStatus status)
    {
        if (id < 1) return Result.Failure(ErrorMessages.BadRequestError);

        var gateway = await paymentGatewayRepository.GetByIdAsync(id);

        if (gateway is null || gateway.IsDeleted) return Result.Failure(ErrorMessages.NotFoundError);

        if (gateway.IsDefault && status != GatewayStatus.Default)
            return Result.Failure(DefaultIsRequiredError);

        await ApplyStatusAsync(gateway, status);
        paymentGatewayRepository.Update(gateway);
        await paymentGatewayRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    /// <summary>
    /// One default and one backup at a time, never the same gateway. The old holder loses the flag
    /// in the same save, so the database never has two.
    /// </summary>
    private async Task ApplyStatusAsync(PaymentGateway gateway, GatewayStatus status)
    {
        gateway.IsDefault = status == GatewayStatus.Default;
        gateway.IsBackup = status == GatewayStatus.Backup;

        if (status == GatewayStatus.Other) return;

        var others = await paymentGatewayRepository.GetAllAsync(g =>
            g.Id != gateway.Id && (status == GatewayStatus.Default ? g.IsDefault : g.IsBackup));

        foreach (var other in others)
        {
            if (status == GatewayStatus.Default) other.IsDefault = false;
            else other.IsBackup = false;

            paymentGatewayRepository.Update(other);
        }
    }

    public async Task<PaymentGatewayViewModel?> GetPaymentGatewayByTypeAsync(PaymentGatewayType type)
    {
        return (await paymentGatewayRepository.FirstOrDefaultAsync(s => s.GatewayType == type && !s.IsDeleted))
            ?.MapToGatewayViewModel();
    }

    public async Task<List<PaymentGatewayInfoViewModel>> GetActiveGatewaysAsync() =>
        (await paymentGatewayRepository.GetAllAsync(g => g.IsActive && !g.IsDeleted))
        .OrderByDescending(g => g.IsDefault).ThenBy(g => g.Id)
        .Select(g => new PaymentGatewayInfoViewModel
        {
            Id = g.Id, Title = g.Title, Image = g.Image, GatewayType = g.GatewayType, GatewayStatus = g.IsDefault ? GatewayStatus.Default : GatewayStatus.Other
        }).ToList();

    public async Task<PaymentGatewayInfoViewModel> GetDefaultGateway()
    {
        var gateway =await paymentGatewayRepository.FirstOrDefaultAsync(g => g.IsDefault);
        if (gateway is not null)
        {
            return new PaymentGatewayInfoViewModel()
            {
                Id = gateway.Id,
                GatewayStatus = gateway.IsDefault ? GatewayStatus.Default : GatewayStatus.Other,
                GatewayType = gateway.GatewayType,
                Title = gateway.Title,
            };
        }
        return null;
    }
}