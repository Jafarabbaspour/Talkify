using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Web.Controllers;

namespace TaskjooSite.Web.Areas.Admin.Controllers;

[Area("Admin")]
// [Authorize]
public class AdminBaseController : BaseController;

