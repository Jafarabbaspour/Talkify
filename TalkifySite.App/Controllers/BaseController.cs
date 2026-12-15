using Microsoft.AspNetCore.Mvc;
using TalkifySite.Domain.Shared;

namespace TalkifySite.App.Controllers;

public class BaseController : Controller
{
    protected void ShowToasterSuccessMessage(string message) => TempData[MessageKey.ToasterSuccessMessage] = message;
    protected void ShowToasterErrorMessage(string message) => TempData[MessageKey.ToasterErrorMessage] = message;
}
