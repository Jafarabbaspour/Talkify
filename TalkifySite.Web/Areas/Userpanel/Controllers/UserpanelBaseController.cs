using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Web.Controllers;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[Area("Userpanel")]
[Authorize]
public class UserpanelBaseController : BaseController;
