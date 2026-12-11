
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Data.Statics;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.Admin)]
public class HomeController : AdminBaseController
{
    public IActionResult Index()
    {
        return View();
    }
}