
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Data.Statics;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

[InvokePermission(PermissionName.Admin)]
public class HomeController : AdminBaseController
{
    public IActionResult Index()
    {
        return View();
    }
}