using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.App.Controllers;

/// <summary>Where UseStatusCodePagesWithReExecute and UseExceptionHandler land.</summary>
[IgnoreAntiforgeryToken] // a re-executed POST stays a POST
public class ErrorController : Controller
{
    [Route("/error/{code:int}")]
    public IActionResult Status(int code)
    {
        if (code is not (403 or 404)) return StatusCode(code);
        Response.StatusCode = code;
        return View("Status", code);
    }

    /// <summary>No layout and no database: either of them may be what failed.</summary>
    [Route("/server-error")]
    public IActionResult ServerError()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return Content("<!doctype html><html lang=\"fa\" dir=\"rtl\"><head><meta charset=\"utf-8\"><title>خطای سرور</title></head>" +
                       "<body><h1>خطایی در سرور رخ داد</h1><p>کمی بعد دوباره تلاش کنید.</p></body></html>",
            "text/html; charset=utf-8");
    }
}
