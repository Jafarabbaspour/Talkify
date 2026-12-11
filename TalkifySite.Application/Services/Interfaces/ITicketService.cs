using TalkifySite.Domain.ViewModels.Client.Ticket;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Ticket;

namespace TalkifySite.Application.Services.Interfaces;

public interface ITicketService
{
    #region Admin

    Task<Result<AdminFilterTicketsViewModel>> FilterAsync(AdminFilterTicketsViewModel filter);
    Task<Result<AdminTicketViewModel>> GetByIdAsync(int id);
    Task<Result<AdminUpdateTicketViewModel>> FillModelForUpdateAsync(int id);
    Task<Result> ToggleCloseTicketAsync(int id, int userId);    
    Task CloseOldTicketsAsync();    

    Task<Result<int>> CreateAsync(AdminCreateTicketViewModel model);
    Task<Result> UpdateAsync(AdminUpdateTicketViewModel model);
    Task<Result> DeleteOrRecoverAsync(int id);
    
    #endregion

    #region Client

    Task<Result<int>> CreateAsync(ClientCreateTicketViewModel model);   
    Task<Result<ClientFilterTicketsViewModel>> FilterAsync(ClientFilterTicketsViewModel filter);
    Task<Result<ClientTicketViewModel>> GetByIdForUserPanelAsync(int id);

    /// <summary>All of one user's tickets, newest first, with the date of their latest message.</summary>
    Task<List<ClientTicketViewModel>> GetUserTicketsAsync(int userId);

    /// <summary>A ticket with its conversation, only when <paramref name="userId"/> owns it; marks it read.</summary>
    Task<Result<ClientTicketViewModel>> GetByIdForUserPanelAsync(int id, int userId);

    /// <summary>The owner closes or reopens their ticket.</summary>
    Task<Result> ToggleCloseTicketForUserAsync(int id, int userId);

    #endregion
}