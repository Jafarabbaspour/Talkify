using TalkifySite.Domain.Enums.Captcha;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Controllers;

public class CaptchaController : BaseController
{
    [HttpGet("/captcha/refresh/{section}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Refresh(CaptchaSection section) =>
        // an unknown name fails binding and would leave section at its first value
        ModelState.IsValid && Enum.IsDefined(section) ? ViewComponent("Captcha", new { section }) : NotFound();
}
