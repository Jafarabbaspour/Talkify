using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.ViewComponents;

public class CustomerReviewViewComponent(ICustomerReviewService customerReviewService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await customerReviewService.MainPageCustomersReview();
        return View("CustomerReview", model);
    }
}