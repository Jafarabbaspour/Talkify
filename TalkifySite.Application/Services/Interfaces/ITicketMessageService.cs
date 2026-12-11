using TalkifySite.Domain.ViewModels.Client.TicketMessage;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.TicketMessage;

namespace TalkifySite.Application.Services.Interfaces;

public interface ITicketMessageService
{
    #region Admin

    Task<Result> CreateAsync(AdminCreateTicketMessageViewModel model);

    #endregion

    #region Client

    Task<Result> CreateAsync(ClientCreateTicketMessageViewModel model);

    #endregion
}