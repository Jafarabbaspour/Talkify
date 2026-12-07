using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Application.Services.Interfaces;

namespace TaskjooSite.Web.ViewComponents;

public class CustomerReviewViewComponent(ICustomerReviewService customerReviewService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await customerReviewService.MainPageCustomersReview();
        return View("CustomerReview", model);
    }
}