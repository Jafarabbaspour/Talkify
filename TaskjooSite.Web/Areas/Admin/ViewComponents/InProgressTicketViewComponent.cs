using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.Ticket;
using TaskjooSite.Domain.ViewModels.Admin.Ticket;
using Microsoft.AspNetCore.Mvc;

namespace TaskjooSite.Web.Areas.Admin.ViewComponents;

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