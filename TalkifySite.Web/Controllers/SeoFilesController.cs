using System.Text;
using TalkifySite.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Controllers;

/// <summary>robots.txt and sitemap.xml, built from the SEO settings and the published content.</summary>
public class SeoFilesController(ISeoService seoService) : Controller
{
    [HttpGet("/robots.txt")]
    public async Task<IActionResult> Robots(CancellationToken cancellationToken) =>
        Content(await seoService.GetRobotsTxtAsync(cancellationToken), "text/plain", Encoding.UTF8);

    [HttpGet("/sitemap.xml")]
    public async Task<IActionResult> Sitemap(CancellationToken cancellationToken)
    {
        var xml = await seoService.GetSitemapXmlAsync(cancellationToken);

        return xml is null ? NotFound() : Content(xml, "application/xml", Encoding.UTF8);
    }
}
