using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

public class HomeController : UserpanelBaseController
{
    public IActionResult Index() => View();
}
