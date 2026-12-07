using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.ContactUs;
using Microsoft.AspNetCore.Mvc;

namespace TaskjooSite.Web.Areas.Admin.ViewComponents;

public class InProgressContactUsViewComponent(IContactFormService contactUsService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var result = await contactUsService.FilterAsync(new()
        {
            TakeEntity = 10,
            DeleteStatus = DeleteStatus.NotDeleted,
            ContactUsStatus = ContactUsStatus.InProcess
        });
        return View("InProgressContactUs", result);
    }
}