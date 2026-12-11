using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class CustomersViewComponent(ICustomerService customerService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var customers = await customerService.GetCustomersList();
        return View("Customers" , customers);
    }
}