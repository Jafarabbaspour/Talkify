using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Api;
using TalkifySite.Domain.Models.Api;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Api;

namespace TalkifySite.Application.Services.Implementations;

public class ApiRequestService(IApiRequestRepository repository, ISmsService smsService,
    IAdminNotificationService adminNotifications) : IApiRequestService
{
    public async Task<Result> CreateAsync(ClientApiRequestViewModel model, int? userId)
    {
        var request = new ApiRequest
        {
            Plan = model.Plan,
            Mobile = model.Mobile.ToEnglishNumbers(),
            UserDescription = model.UserDescription.Trim(),
            UserId = userId
        };
        await repository.InsertAsync(request);
        await repository.SaveChangesAsync();
        await adminNotifications.ApiRequestReceivedAsync(request);

        return Result.Success(SuccessMessages.MessageSentSuccessfully);
    }

    public async Task<Result<AdminFilterApiRequestViewModel>> FilterAsync(AdminFilterApiRequestViewModel filter)
    {
        var condition = Filter.GenerateConditions<ApiRequest>();
        var order = Filter.GenerateOrders<ApiRequest>();

        if (!string.IsNullOrWhiteSpace(filter.Mobile))
        {
            var mobile = filter.Mobile.Trim().ToEnglishNumbers();
            condition.Add(x => EF.Functions.Like(x.Mobile, $"%{mobile}%"));
        }

        if (filter.RequestId is { } id) condition.Add(x => x.Id == id);
        if (filter.Plan is { } plan) condition.Add(x => x.Plan == plan);
        if (filter.Status is { } status) condition.Add(x => x.ApiRequestStatus == status);

        await repository.FilterAsync(filter, condition, x => new AdminApiRequestViewModel
        {
            Id = x.Id, Plan = x.Plan, Mobile = x.Mobile, UserId = x.UserId, UserDescription = x.UserDescription,
            Status = x.ApiRequestStatus, ContractAmount = x.ContractAmount, ContractDetails = x.ContractDetails,
            Note = x.Note, SmsText = x.SmsText, CreatedDate = x.CreatedDate
        }, order);

        return Result.Success(filter);
    }

    public async Task<Result<AdminApiSmsViewModel>> FillSmsAsync(int id) =>
        await repository.GetByIdAsync(id) is { } request
            ? Result.Success(new AdminApiSmsViewModel
            {
                Id = id, Mobile = request.Mobile, UserDescription = request.UserDescription, SmsText = request.SmsText!
            })
            : Result.Failure<AdminApiSmsViewModel>(ErrorMessages.NotFoundError);

    public async Task<Result<AdminApiNoteViewModel>> FillNoteAsync(int id) =>
        await repository.GetByIdAsync(id) is { } request
            ? Result.Success(new AdminApiNoteViewModel
            {
                Id = id, Mobile = request.Mobile, UserDescription = request.UserDescription, Note = request.Note!,
                Status = request.ApiRequestStatus == ApiRequestStatus.ContractSigned
                    ? ApiRequestStatus.ContractSigned
                    : ApiRequestStatus.ConnectionWithUserEstablished,
                ContractAmount = request.ContractAmount, ContractDetails = request.ContractDetails
            })
            : Result.Failure<AdminApiNoteViewModel>(ErrorMessages.NotFoundError);

    public async Task<Result> SendSmsAsync(AdminApiSmsViewModel model)
    {
        if (await repository.GetByIdAsync(model.Id) is not { } request)
            return Result.Failure(ErrorMessages.NotFoundError);

        // nothing is recorded unless the message really left
        var sent = await smsService.SendSmsAsync(request.Mobile, model.SmsText);
        if (sent.IsFailure) return sent;

        request.SmsText = model.SmsText;
        MarkContacted(request);
        await repository.SaveChangesAsync();

        return Result.Success("پیامک برای کاربر ارسال شد");
    }

    public async Task<Result> SaveNoteAsync(AdminApiNoteViewModel model, int adminId)
    {
        if (await repository.GetByIdAsync(model.Id) is not { } request)
            return Result.Failure(ErrorMessages.NotFoundError);

        if (model.Status == ApiRequestStatus.ContractSigned)
        {
            if (model.ContractAmount is not > 0 || string.IsNullOrWhiteSpace(model.ContractDetails))
                return Result.Failure("برای قرارداد امضا شده، مبلغ و جزئیات قرارداد را وارد کنید");

            request.ContractAmount = model.ContractAmount;
            request.ContractDetails = model.ContractDetails;
        }

        request.Note = model.Note;
        request.AdminId = adminId;
        // the admin chose this one by hand, so it may also correct a wrong "signed"
        request.ApiRequestStatus = model.Status == ApiRequestStatus.ContractSigned
            ? ApiRequestStatus.ContractSigned
            : ApiRequestStatus.ConnectionWithUserEstablished;
        await repository.SaveChangesAsync();

        return Result.Success("یادداشت ذخیره شد");
    }

    // an SMS never takes a signed contract back a step
    private static void MarkContacted(ApiRequest request)
    {
        if (request.ApiRequestStatus == ApiRequestStatus.Pending)
            request.ApiRequestStatus = ApiRequestStatus.ConnectionWithUserEstablished;
    }
}
