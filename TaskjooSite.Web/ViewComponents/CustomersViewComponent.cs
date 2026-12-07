using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.ViewComponents;

public class CustomersViewComponent(ICustomerService customerService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var customers = await customerService.GetCustomersList();
        return View("Customers" , customers);
    }
}