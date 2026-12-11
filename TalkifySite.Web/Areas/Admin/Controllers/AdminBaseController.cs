using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Web.Controllers;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[Area("Admin")]
// [Authorize]
public class AdminBaseController : BaseController;

