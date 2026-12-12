using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.Controllers;

/// <summary>Where UseStatusCodePagesWithReExecute and UseExceptionHandler land.</summary>
[IgnoreAntiforgeryToken] // a re-executed POST stays a POST
public class ErrorController(ISeoService seoService, ILogger<ErrorController> logger) : Controller
{
    [Route("/error/{code:int}")]
    public async Task<IActionResult> Status(int code)
    {
        var path = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;

        // panels keep only the status code, no site page
        if (path is null || path.StartsWith("/admin", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/userpanel", StringComparison.OrdinalIgnoreCase))
            return StatusCode(code);

        // broken addresses are listed in the SEO module, so the admin can redirect them
        if (code == StatusCodes.Status404NotFound && HttpMethods.IsGet(Request.Method))
        {
            try
            {
                await seoService.RegisterNotFoundAsync(path, Request.Headers.Referer.ToString(), HttpContext.RequestAborted);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Could not log the missing address {Path}", path);
            }
        }

        return code is 403 or 404 ? Page(code) : StatusCode(code);
    }

    /// <summary>No layout and no database: either of them may be what failed.</summary>
    [Route("/server-error")]
    public IActionResult ServerError()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return Content("<!doctype html><html lang=\"fa\" dir=\"rtl\"><head><meta charset=\"utf-8\"><title>خطای سرور</title></head>" +
                       "<body><h1>خطایی در سرور رخ داد</h1><p>کمی بعد دوباره تلاش کنید.</p>" +
                       $"<p dir=\"ltr\">{System.Net.WebUtility.HtmlEncode(HttpContext.TraceIdentifier)}</p></body></html>",
            "text/html; charset=utf-8");
    }

    private ViewResult Page(int code)
    {
        Response.StatusCode = code;
        return View("Status", code);
    }
}
