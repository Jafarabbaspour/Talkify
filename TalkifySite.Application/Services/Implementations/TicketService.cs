using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.TicketMappings;
using TalkifySite.Application.Mappers.TicketMessageMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.Ticket;
using TalkifySite.Domain.Models.Ticket;
using TalkifySite.Domain.ViewModels.Client.Ticket;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Ticket;
using TalkifySite.Domain.ViewModels.Client.TicketPriority;

namespace TalkifySite.Application.Services.Implementations;

public class TicketService(
    ITicketRepository ticketRepository,
    ITicketMessageRepository ticketMessageRepository,
    ITicketPriorityRepository ticketPriorityRepository,
    IAdminNotificationService adminNotifications) : ITicketService
{
    #region Admin

    public async Task<Result<AdminFilterTicketsViewModel>> FilterAsync(AdminFilterTicketsViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<Ticket>();
        var orders = Filter.GenerateOrders<Ticket>();

        #region Filters

        if (!filter.Title.IsNullOrEmptyOrWhiteSpace())
            conditions.Add(x => EF.Functions.Like(x.Title, $"%{filter.Title}%"));

        if (filter.UserId > 0)
            conditions.Add(x => x.UserId == filter.UserId);

        if (filter.PriorityId > 0)
            conditions.Add(x => x.PriorityId == filter.PriorityId);

        switch (filter.TicketStatus)
        {
            case FilterByTicketStatus.Closed:
                conditions.Add(x => x.TicketStatus == TicketStatus.Closed);
                break;

            case FilterByTicketStatus.InProgress:
                conditions.Add(x => x.TicketStatus == TicketStatus.InProgress);
                break;

            case FilterByTicketStatus.SupporterAnswered:
                conditions.Add(x => x.TicketStatus == TicketStatus.SupporterAnswered);
                break;

            case FilterByTicketStatus.PendingForUserAnswer:
                conditions.Add(x => x.TicketStatus == TicketStatus.PendingForUserAnswer);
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

        switch (filter.DeleteStatus)
        {
            case DeleteStatus.Deleted:
                conditions.Add(x => x.IsDeleted);
                break;

            case DeleteStatus.NotDeleted:
                conditions.Add(x => !x.IsDeleted);
                break;
        }

        #endregion

        await ticketRepository.FilterAsync(filter, conditions, x => x.MapToAdminTicketViewModel(), orders, includes: [nameof(Ticket.Priority), nameof(Ticket.User)]);
        return filter;
    }

    public async Task<Result<AdminTicketViewModel>> GetByIdAsync(int id)
    {
        if (id < 1)
            return Result.Failure<AdminTicketViewModel>(ErrorMessages.BadRequestError);


        var ticket = await ticketRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, includes:
        [
            nameof(Ticket.TicketMessages),
            $"{nameof(Ticket.TicketMessages)}.{nameof(TicketMessage.Sender)}",
            nameof(Ticket.Priority),
            nameof(Ticket.User)
        ]);

        if (ticket is null)
            return Result.Failure<AdminTicketViewModel>(ErrorMessages.NotFoundError);

        #region Mark as Read

        //Mark ticket as read
        if (!ticket.ReadBySupporter)
        {
            ticket.ReadBySupporter = true;
            ticketRepository.Update(ticket);
            await ticketRepository.SaveChangesAsync();   
        }

        //Mark ticket messages as read
        await ticketMessageRepository.ExecuteUpdateAsync(
            x => x.TicketId == ticket.Id,
            x => x.SetProperty(c => c.ReadBySupporter, true));

        #endregion

        return ticket.MapToAdminTicketViewModel();
    }

    public async Task<Result<AdminUpdateTicketViewModel>> FillModelForUpdateAsync(int id)
    {
        if (id < 1)
            return Result.Failure<AdminUpdateTicketViewModel>(ErrorMessages.BadRequestError);

        var ticket = await ticketRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (ticket is null)
            return Result.Failure<AdminUpdateTicketViewModel>(ErrorMessages.NotFoundError);

        return ticket.MapToAdminUpdateTicketViewModel();
    }

    public async Task<Result> ToggleCloseTicketAsync(int id, int userId)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var ticket = await ticketRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, includes: nameof(Ticket.TicketMessages));

        if (ticket is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        if (ticket.TicketStatus is not TicketStatus.Closed)
        {
            ticket.TicketStatus = TicketStatus.Closed;
        }
        else
        {
            var lastMessage = ticket.TicketMessages.Last(x => x.TicketId == id);
            var ticketMessageCounts = ticket.TicketMessages.Count;
            ticket.TicketStatus = lastMessage.SenderId == userId ? (ticketMessageCounts > 1 ? TicketStatus.SupporterAnswered : TicketStatus.PendingForUserAnswer) : TicketStatus.InProgress;
        }

        ticketRepository.Update(ticket);
        await ticketRepository.SaveChangesAsync();

        return Result.Success();
    }

    public async Task CloseOldTicketsAsync()
    {
        var oneMonthAgo = DateTime.Now.AddMonths(-1).Date;
        await ticketRepository.ExecuteUpdateAsync(
            x => x.TicketStatus == TicketStatus.SupporterAnswered &&
                 x.ReadByUser &&
                 x.TicketMessages.Any() &&
                 x.TicketMessages
                     .OrderByDescending(c => c.CreatedDate)
                     .FirstOrDefault()!.CreatedDate.Date < oneMonthAgo,
            x => x.SetProperty(c => c.TicketStatus, TicketStatus.Closed)
        );
    }


    public async Task<Result<int>> CreateAsync(AdminCreateTicketViewModel model)
    {
        #region Validations

        if (model.TicketMessage.SenderId < 1)
            return Result.Failure<int>(ErrorMessages.BadRequestError);

        #endregion

        var ticket = model.MapToTicket();

        await ticketRepository.InsertAsync(ticket);
        await ticketRepository.SaveChangesAsync();

        #region Add Ticket Message

        var ticketMessage = model.TicketMessage.MapTicketMessage();

        ticketMessage.TicketId = ticket.Id;

        if (model.TicketMessage.Attachment is not null)
        {
            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(model.TicketMessage.Attachment.FileName);
            var result = await model.TicketMessage.Attachment.AddFilesToServer(fileName, FilePaths.TicketMessageAttachmentFile, customFolderPath: "/App_Data");
            if (result.IsFailure)
                return Result.Failure<int>(result.Message);

            ticketMessage.Attachment = result.Value;
        }

        await ticketMessageRepository.InsertAsync(ticketMessage);
        await ticketMessageRepository.SaveChangesAsync();

        #endregion

        return Result.Success(ticket.Id, SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result> UpdateAsync(AdminUpdateTicketViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var ticket = await ticketRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (ticket is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        ticket.MapToTicket(model);

        ticketRepository.Update(ticket);
        await ticketRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(int id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var ticket = await ticketRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (ticket is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = ticketRepository.SoftDeleteOrRecover(ticket);
        await ticketRepository.SaveChangesAsync();

        return Result.Success(result ? SuccessMessages.DeleteSuccess : SuccessMessages.RecoverSuccess);
    }

    #endregion

    #region Client

    public async Task<Result<int>> CreateAsync(ClientCreateTicketViewModel model)
    {
        #region Validations

        if (model.Message is null || model.Message.SenderId < 1 || model.UserId < 1)
            return Result.Failure<int>(ErrorMessages.BadRequestError);

        if (!await ticketPriorityRepository.AnyAsync(x => x.Id == model.PriorityId && !x.IsDeleted))
            return Result.Failure<int>(ErrorMessages.BadRequestError);

        #endregion

        var ticket = model.MapToTicket();

        await ticketRepository.InsertAsync(ticket);
        await ticketRepository.SaveChangesAsync();

        #region Add Ticket Message

        var ticketMessage = model.Message.MapTicketMessage();

        ticketMessage.TicketId = ticket.Id;

        if (model.Message.Attachment is not null)
        {
            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(model.Message.Attachment.FileName);
            var result = await model.Message.Attachment.AddFilesToServer(fileName, FilePaths.TicketMessageAttachmentFile, customFolderPath: "/App_Data");
            if (result.IsFailure)
                return Result.Failure<int>(result.Message);

            ticketMessage.Attachment = result.Value;
        }

        await ticketMessageRepository.InsertAsync(ticketMessage);
        await ticketMessageRepository.SaveChangesAsync();

        #endregion

        await adminNotifications.TicketCreatedAsync(ticket, ticketMessage.Message);

        return Result.Success(ticket.Id, SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<ClientFilterTicketsViewModel>> FilterAsync(ClientFilterTicketsViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<Ticket>();
        var orders = Filter.GenerateOrders<Ticket>();

        #region Filters

        conditions.Add(x => x.UserId == filter.UserId);
        conditions.Add(x => !x.IsDeleted);

        #endregion

        await ticketRepository.FilterAsync(filter, conditions, x => x.MapToClientTicketViewModel(), orders, includes: [nameof(Ticket.Priority), nameof(Ticket.User)]);
        return filter;
    }

    public async Task<Result<ClientTicketViewModel>> GetByIdForUserPanelAsync(int id)
    {
        if (id < 1)
            return Result.Failure<ClientTicketViewModel>(ErrorMessages.BadRequestError);


        var ticket = await ticketRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, includes:
        [
            nameof(Ticket.TicketMessages),
            $"{nameof(Ticket.TicketMessages)}.{nameof(TicketMessage.Sender)}",
            nameof(Ticket.Priority),
            nameof(Ticket.User)
        ]);

        if (ticket is null)
            return Result.Failure<ClientTicketViewModel>(ErrorMessages.NotFoundError);

        #region Mark as Read

        //Mark ticket as read
        if (!ticket.ReadByUser)
        {
            ticket.ReadByUser = true;
            ticketRepository.Update(ticket);
            await ticketRepository.SaveChangesAsync();   
        }

        //Mark ticket messages as read
        await ticketMessageRepository.ExecuteUpdateAsync(
            x => x.TicketId == ticket.Id,
            x => x.SetProperty(c => c.ReadByUser, true));

        #endregion
        
        return ticket.MapToClientTicketViewModel();
    }

    public async Task<List<ClientTicketViewModel>> GetUserTicketsAsync(int userId)
    {
        if (userId < 1)
            return [];

        var tickets = await ticketRepository.GetAllAsync(x => new ClientTicketViewModel
            {
                Id = x.Id,
                Title = x.Title,
                TicketStatus = x.TicketStatus,
                ReadByUser = x.ReadByUser,
                ReadBySupporter = x.ReadBySupporter,
                CreatedDate = x.CreatedDate,
                LastActivityDate = x.TicketMessages.Max(m => (DateTime?)m.CreatedDate) ?? x.CreatedDate,
                Priority = new ClientTicketPriorityViewModel { Id = x.PriorityId, Title = x.Priority.Title }
            },
            x => x.UserId == userId && !x.IsDeleted);

        return tickets.OrderByDescending(x => x.CreatedDate).ToList();
    }

    public async Task<Result<ClientTicketViewModel>> GetByIdForUserPanelAsync(int id, int userId)
    {
        if (id < 1 || userId < 1)
            return Result.Failure<ClientTicketViewModel>(ErrorMessages.BadRequestError);

        // the owner is part of the lookup: someone else's ticket is simply not found
        var ticket = await ticketRepository.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && !x.IsDeleted, includes:
        [
            nameof(Ticket.TicketMessages),
            $"{nameof(Ticket.TicketMessages)}.{nameof(TicketMessage.Sender)}",
            nameof(Ticket.Priority),
            nameof(Ticket.User)
        ]);

        if (ticket is null)
            return Result.Failure<ClientTicketViewModel>(ErrorMessages.NotFoundError);

        if (!ticket.ReadByUser)
        {
            ticket.ReadByUser = true;
            ticketRepository.Update(ticket);
            await ticketRepository.SaveChangesAsync();
        }

        await ticketMessageRepository.ExecuteUpdateAsync(
            x => x.TicketId == ticket.Id && !x.ReadByUser,
            x => x.SetProperty(c => c.ReadByUser, true));

        var model = ticket.MapToClientTicketViewModel();
        model.Messages = model.Messages?.OrderBy(x => x.CreatedDate).ThenBy(x => x.Id).ToList() ?? [];
        model.LastActivityDate = model.Messages.Count > 0 ? model.Messages[^1].CreatedDate : model.CreatedDate;
        return model;
    }

    public async Task<Result> ToggleCloseTicketForUserAsync(int id, int userId)
    {
        if (id < 1 || userId < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var ticket = await ticketRepository.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && !x.IsDeleted,
            includes: nameof(Ticket.TicketMessages));

        if (ticket is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        string message;
        if (ticket.TicketStatus is not TicketStatus.Closed)
        {
            ticket.TicketStatus = TicketStatus.Closed;
            message = "تیکت بسته شد.";
        }
        else
        {
            // reopened: whoever wrote last decides who has to answer now
            var lastMessage = ticket.TicketMessages.OrderBy(x => x.CreatedDate).ThenBy(x => x.Id).LastOrDefault();
            ticket.TicketStatus = lastMessage is null || lastMessage.SenderId == userId
                ? TicketStatus.InProgress
                : TicketStatus.SupporterAnswered;
            ticket.ReadBySupporter = false;
            message = "تیکت دوباره باز شد.";
        }

        ticketRepository.Update(ticket);
        await ticketRepository.SaveChangesAsync();

        return Result.Success(message);
    }

    #endregion
}