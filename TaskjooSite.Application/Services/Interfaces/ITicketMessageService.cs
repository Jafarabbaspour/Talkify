using TaskjooSite.Domain.ViewModels.Client.TicketMessage;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.TicketMessage;

namespace TaskjooSite.Application.Services.Interfaces;

public interface ITicketMessageService
{
    #region Admin

    Task<Result> CreateAsync(AdminCreateTicketMessageViewModel model);

    #endregion

    #region Client

    Task<Result> CreateAsync(ClientCreateTicketMessageViewModel model);

    #endregion
}