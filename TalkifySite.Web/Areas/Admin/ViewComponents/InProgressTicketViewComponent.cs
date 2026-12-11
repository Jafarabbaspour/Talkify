using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.Ticket;
using TalkifySite.Domain.ViewModels.Admin.Ticket;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Areas.Admin.ViewComponents;

public class InProgressTicketViewComponent(ITicketService ticketService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var result = await ticketService.FilterAsync(new AdminFilterTicketsViewModel
        {
            TicketStatus = FilterByTicketStatus.InProgress,
            DeleteStatus = DeleteStatus.NotDeleted,
            TakeEntity = 10,
        });
        return View("InProgressTicket", result.Value);
    }
}