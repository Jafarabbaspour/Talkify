using Microsoft.AspNetCore.Razor.TagHelpers;

namespace TalkifySite.Web.Helpers.TagHelpers;

[HtmlTargetElement(TagName, TagStructure = TagStructure.NormalOrSelfClosing)]
public class UserPanelBreadcrumbTagHelper : TagHelper   
{
    private const string TagName = "breadcrumb";
    private const string PageTitleAttributeName = "page-title";
    private const string DashboardHrefAttrName = "dashboard-href";

    /// <summary>
    /// title of the page
    /// </summary>
    [HtmlAttributeName(PageTitleAttributeName)]
    public required string PageTitle { get; set; }

    [HtmlAttributeName(DashboardHrefAttrName)]
    public string DashboardHref { get; set; } = "/dashboard"; 

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var cc = await output.GetChildContentAsync();
        output.TagName = "span";
        output.Attributes.SetAttribute("class", "d-none d-md-block fs-14 text-black-50 right-breadcrumb");
        output.Content.SetHtmlContent($"<ul class=\"page-action flex-column flex-lg-row list-unstyled ms-auto mb-0 gap-3 d-flex align-items-start align-items-lg-center justify-content-end\"><div class=\"page-name fs-20 fw-bold ms-0 ms-lg-3 position-relative\">\r\n{PageTitle}\r\n</div><nav aria-label=\"breadcrumb\"><ol class=\"breadcrumb mb-0 fs-6\">\r\n<li class=\"breadcrumb-item\">\r\n<a href=\"{DashboardHref}\">\r\nداشبورد\r\n</a>\r\n</li>{cc.GetContent()}\r\n</ol></nav></ul>");
    }
}