using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.TicketMessageMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Ticket;
using TalkifySite.Domain.ViewModels.Client.TicketMessage;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.TicketMessage;

namespace TalkifySite.Application.Services.Implementations;

public class TicketMessageService(ITicketMessageRepository ticketMessageRepository, ITicketRepository ticketRepository) : ITicketMessageService
{
    #region Admin

    public async Task<Result> CreateAsync(AdminCreateTicketMessageViewModel model)
    {
        #region Validations

        if (model.SenderId < 1 || model.TicketId < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        if (await ticketRepository.AnyAsync(x => x.Id == model.TicketId && x.TicketStatus == TicketStatus.Closed))
            return Result.Failure(ErrorMessages.TicketIsClosed);

        #endregion

        var ticketMessage = model.MapTicketMessage();

        #region Attachment

        if (model.Attachment is not null)
        {
            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(model.Attachment.FileName);
            var result = await model.Attachment.AddFilesToServer(fileName, FilePaths.TicketMessageAttachmentFile, customFolderPath: "/App_Data");
            if (result.IsFailure)
                return Result.Failure(result.Message);

            ticketMessage.Attachment = result.Value;
        }

        #endregion

        #region Update Ticket Status

        bool ticketIsPendingForUserAnswer = await ticketRepository.AnyAsync(x => x.Id == model.TicketId
                                                                                 && !x.TicketMessages.Any(s => s.SenderId != model.SenderId));
        await ticketRepository.ExecuteUpdateAsync(
            x => x.Id == model.TicketId,
            x => x.SetProperty(c => c.TicketStatus, ticketIsPendingForUserAnswer ? TicketStatus.PendingForUserAnswer : TicketStatus.SupporterAnswered));

        #endregion

        await ticketMessageRepository.InsertAsync(ticketMessage);
        await ticketMessageRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    #endregion

    #region Client

    public async Task<Result> CreateAsync(ClientCreateTicketMessageViewModel model)
    {
        #region Validations

        if (model.SenderId < 1 || model.TicketId < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        // a user answers only their own ticket
        if (!await ticketRepository.AnyAsync(x => x.Id == model.TicketId && x.UserId == model.SenderId && !x.IsDeleted))
            return Result.Failure(ErrorMessages.NotFoundError);

        if (await ticketRepository.AnyAsync(x => x.Id == model.TicketId && x.TicketStatus == TicketStatus.Closed))
            return Result.Failure(ErrorMessages.TicketIsClosed);

        #endregion

        var ticketMessage = model.MapTicketMessage();

        #region Attachment

        if (model.Attachment is not null)
        {
            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(model.Attachment.FileName);
            var result = await model.Attachment.AddFilesToServer(fileName, FilePaths.TicketMessageAttachmentFile, customFolderPath: "/App_Data");
            if (result.IsFailure)
                return Result.Failure(result.Message);

            ticketMessage.Attachment = result.Value;
        }

        #endregion

        #region Update Ticket Status

        await ticketRepository.ExecuteUpdateAsync(
            x => x.Id == model.TicketId,
            x => x
                .SetProperty(c => c.TicketStatus, TicketStatus.InProgress)
                .SetProperty(c => c.ReadBySupporter, false));

        #endregion

        await ticketMessageRepository.InsertAsync(ticketMessage);
        await ticketMessageRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    #endregion
}