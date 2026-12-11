using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.ContactUs;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Areas.Admin.ViewComponents;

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