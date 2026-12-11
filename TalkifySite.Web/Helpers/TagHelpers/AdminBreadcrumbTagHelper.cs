using Microsoft.AspNetCore.Razor.TagHelpers;

namespace TalkifySite.Web.Helpers.TagHelpers;

[HtmlTargetElement(TagName, TagStructure = TagStructure.NormalOrSelfClosing)]
public class AdminBreadcrumbTagHelper : TagHelper
{
    private const string TagName = "breadcrumb";
    private const string PageTitleAttributeName = "page-title";

    /// <summary>
    /// title of the page
    /// </summary>
    [HtmlAttributeName(PageTitleAttributeName)]
    public required string PageTitle { get; set; }

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var cc = await output.GetChildContentAsync();
        output.TagName = "div";
        output.Attributes.SetAttribute("class", "card card-body p-3 mb-2");
        output.Content.SetHtmlContent($"\r\n<div class=\"row align-items-center\">\r\n<div class=\"col-12\">\r\n<div class=\"d-sm-flex align-items-center justify-content-between\">\r\n<h4 class=\"mb-4 mb-sm-0 fs-5 card-title\">{PageTitle}</h4>\r\n<nav class=\"py-2\" style=\"--bs-breadcrumb-divider: '/'\" aria-label=\"breadcrumb\">\r\n<ol class=\"breadcrumb\">\r\n<li class=\"breadcrumb-item d-flex align-items-center\">\r\n<a class=\"text-muted text-decoration-none d-flex\" href=\"/Admin\">\r\n<i class=\"fa-regular fa-house-chimney fs-5\"></i>\r\n</a>\r\n</li>{cc.GetContent()}</ol>\r\n</nav>\r\n</div>\r\n</div>\r\n</div>");
    }
}