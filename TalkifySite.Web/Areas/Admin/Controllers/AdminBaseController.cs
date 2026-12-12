using TalkifySite.Web.ActionFilters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Web.Controllers;

namespace TalkifySite.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
// the floor for the whole area. not InvokePermission(Admin): a controller's own InvokePermission would replace it
[RequireAdmin]
public class AdminBaseController : BaseController;

