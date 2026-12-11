using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.ContactUsInformation;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.UpdateContactUsInformation)]
public class ContactUsInformationController(IContactInformationService contactUsInformationService) : AdminBaseController
{
    #region Update

    [HttpGet]
    public async Task<IActionResult> Update()
    {
        var result = await contactUsInformationService.GetContactUsInformationAsync();
        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(AdminUpdateContactUsInformationViewModel model)
    {
        #region Valication

        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ErrorMessages.NotValid);
            return View(model);
        }

        #endregion

        var result = await contactUsInformationService.UpdateAsync(model);
        ShowToasterSuccessMessage(result.Message);

        return View(model);
    }

    #endregion
}